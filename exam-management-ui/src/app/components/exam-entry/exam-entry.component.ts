import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  Component,
  DestroyRef,
  EventEmitter,
  OnInit,
  Output,
  inject
} from '@angular/core';
import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import {
  catchError,
  debounceTime,
  distinctUntilChanged,
  finalize,
  of,
  startWith,
  switchMap,
  take
} from 'rxjs';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ExamCreateRequest, ExamResult } from '../../models/exam';
import { Student } from '../../models/student';
import { Subject } from '../../models/subject';
import { ExamService } from '../../services/exam.service';
import { getApiErrorMessage } from '../../services/api-error.util';
import { StudentService } from '../../services/student.service';
import { SubjectService } from '../../services/subject.service';

interface SubjectRow {
  subjectId: number;
  subjectName: string;
  marks: number;
}

@Component({
  selector: 'app-exam-entry',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './exam-entry.component.html',
  styleUrl: './exam-entry.component.css'
})
export class ExamEntryComponent implements OnInit {
  @Output() readonly examSaved = new EventEmitter<ExamResult>();

  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  private readonly studentService = inject(StudentService);
  private readonly subjectService = inject(SubjectService);
  private readonly examService = inject(ExamService);

  readonly examForm = this.formBuilder.nonNullable.group({
    studentSearch: ['', Validators.required],
    examYear: [String(new Date().getFullYear()), [
      Validators.required,
      Validators.pattern(/^\d{4}$/),
      Validators.min(1900),
      Validators.max(2100)
    ]]
  });

  readonly subjectForm = this.formBuilder.group({
    subjectSearch: this.formBuilder.nonNullable.control('', Validators.required),
    marks: this.formBuilder.control<number | null>(null, [
      Validators.required,
      Validators.min(0),
      Validators.max(100),
      Validators.pattern(/^\d+$/)
    ])
  });

  studentSuggestions: Student[] = [];
  subjectSuggestions: Subject[] = [];
  selectedStudent: Student | null = null;
  selectedSubject: Subject | null = null;
  subjectRows: SubjectRow[] = [];

  showStudentSuggestions = false;
  showSubjectSuggestions = false;
  studentSelectionTouched = false;
  subjectSelectionTouched = false;
  isStudentLoading = false;
  isSubjectLoading = false;
  isSaving = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.configureStudentAutocomplete();
    this.configureSubjectAutocomplete();
  }

  get totalMark(): number {
    return this.subjectRows.reduce((total, row) => total + row.marks, 0);
  }

  get resultStatus(): 'PASS' | 'FAIL' | 'PENDING' {
    if (this.subjectRows.length === 0) {
      return 'PENDING';
    }

    return this.subjectRows.every(row => row.marks >= 25) ? 'PASS' : 'FAIL';
  }

  get averageMark(): number {
    return this.subjectRows.length === 0
      ? 0
      : Math.round((this.totalMark / this.subjectRows.length) * 100) / 100;
  }

  onStudentInput(): void {
    const value = this.examForm.controls.studentSearch.value;
    if (this.selectedStudent && value !== this.formatStudent(this.selectedStudent)) {
      this.selectedStudent = null;
    }

    this.studentSelectionTouched = true;
    this.showStudentSuggestions = true;
    this.clearMessages();
  }

  onStudentFocus(): void {
    this.showStudentSuggestions = true;
  }

  onStudentBlur(): void {
    window.setTimeout(() => this.showStudentSuggestions = false, 150);
  }

  selectStudent(student: Student): void {
    this.selectedStudent = student;
    this.studentSelectionTouched = true;
    this.examForm.controls.studentSearch.setValue(this.formatStudent(student), {
      emitEvent: false
    });
    this.showStudentSuggestions = false;
    this.clearMessages();
  }

  onSubjectInput(): void {
    const value = this.subjectForm.controls.subjectSearch.value;
    if (this.selectedSubject && value !== this.selectedSubject.subjectName) {
      this.selectedSubject = null;
    }

    this.subjectSelectionTouched = true;
    this.showSubjectSuggestions = true;
    this.clearMessages();
  }

  onSubjectFocus(): void {
    this.showSubjectSuggestions = true;
  }

  onSubjectBlur(): void {
    window.setTimeout(() => this.showSubjectSuggestions = false, 150);
  }

  selectSubject(subject: Subject): void {
    this.selectedSubject = subject;
    this.subjectSelectionTouched = true;
    this.subjectForm.controls.subjectSearch.setValue(subject.subjectName, {
      emitEvent: false
    });
    this.showSubjectSuggestions = false;
    this.clearMessages();
  }

  addSubject(): void {
    this.subjectForm.markAllAsTouched();
    this.subjectSelectionTouched = true;
    this.clearMessages();

    if (!this.selectedSubject) {
      this.errorMessage = 'Select a subject from the autocomplete list.';
      return;
    }

    if (this.subjectForm.controls.marks.invalid) {
      this.errorMessage = 'Marks must be a whole number from 0 to 100.';
      return;
    }

    if (this.subjectRows.some(row => row.subjectId === this.selectedSubject!.subjectId)) {
      this.errorMessage = 'This subject has already been added.';
      return;
    }

    const marks = Number(this.subjectForm.controls.marks.value);
    this.subjectRows = [
      ...this.subjectRows,
      {
        subjectId: this.selectedSubject.subjectId,
        subjectName: this.selectedSubject.subjectName,
        marks
      }
    ];

    this.resetSubjectEditor();
  }

  removeSubject(subjectId: number): void {
    this.subjectRows = this.subjectRows.filter(row => row.subjectId !== subjectId);
    this.clearMessages();
  }

  saveExam(): void {
    this.examForm.markAllAsTouched();
    this.studentSelectionTouched = true;
    this.clearMessages();

    if (!this.selectedStudent) {
      this.errorMessage = 'Select a student from the autocomplete list.';
      return;
    }

    if (this.examForm.controls.examYear.invalid) {
      this.errorMessage = 'Enter a valid four-digit exam year from 1900 to 2100.';
      return;
    }

    if (this.subjectRows.length === 0) {
      this.errorMessage = 'Add at least one subject and mark before saving.';
      return;
    }

    const request: ExamCreateRequest = {
      studentId: this.selectedStudent.studentId,
      examYear: Number(this.examForm.controls.examYear.value),
      subjects: this.subjectRows.map(row => ({
        subjectId: row.subjectId,
        marks: row.marks
      }))
    };

    this.isSaving = true;

    this.examService.create(request)
      .pipe(
        take(1),
        finalize(() => this.isSaving = false)
      )
      .subscribe({
        next: savedExam => {
          this.resetForm(false);
          this.successMessage = `Exam result saved successfully for ${savedExam.studentName}.`;
          this.examSaved.emit(savedExam);
        },
        error: error => {
          this.errorMessage = getApiErrorMessage(
            error,
            'Unable to save the exam result. Check the values and try again.'
          );
        }
      });
  }

  resetForm(clearMessages = true): void {
    this.examForm.reset({
      studentSearch: '',
      examYear: String(new Date().getFullYear())
    });
    this.selectedStudent = null;
    this.studentSelectionTouched = false;
    this.showStudentSuggestions = false;
    this.subjectRows = [];
    this.resetSubjectEditor();

    if (clearMessages) {
      this.clearMessages();
    }
  }

  trackBySubjectId(_index: number, row: SubjectRow): number {
    return row.subjectId;
  }

  private configureStudentAutocomplete(): void {
    this.examForm.controls.studentSearch.valueChanges
      .pipe(
        startWith(''),
        debounceTime(180),
        distinctUntilChanged(),
        switchMap(search => {
          if (this.selectedStudent && search === this.formatStudent(this.selectedStudent)) {
            return of(this.studentSuggestions);
          }

          this.isStudentLoading = true;
          return this.studentService.search(search).pipe(
            catchError((error: HttpErrorResponse) => {
              this.errorMessage = getApiErrorMessage(
                error,
                'Unable to load students.'
              );
              return of([] as Student[]);
            }),
            finalize(() => this.isStudentLoading = false)
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(students => this.studentSuggestions = students);
  }

  private configureSubjectAutocomplete(): void {
    this.subjectForm.controls.subjectSearch.valueChanges
      .pipe(
        startWith(''),
        debounceTime(180),
        distinctUntilChanged(),
        switchMap(search => {
          if (this.selectedSubject && search === this.selectedSubject.subjectName) {
            return of(this.subjectSuggestions);
          }

          this.isSubjectLoading = true;
          return this.subjectService.search(search).pipe(
            catchError((error: HttpErrorResponse) => {
              this.errorMessage = getApiErrorMessage(
                error,
                'Unable to load subjects.'
              );
              return of([] as Subject[]);
            }),
            finalize(() => this.isSubjectLoading = false)
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(subjects => this.subjectSuggestions = subjects);
  }

  private resetSubjectEditor(): void {
    this.subjectForm.reset({
      subjectSearch: '',
      marks: null
    });
    this.selectedSubject = null;
    this.subjectSelectionTouched = false;
    this.showSubjectSuggestions = false;
  }

  private formatStudent(student: Student): string {
    return `${student.studentName} — ${student.mail}`;
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }
}
