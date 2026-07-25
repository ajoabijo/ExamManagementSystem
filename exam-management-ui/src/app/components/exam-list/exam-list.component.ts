import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { finalize, take } from 'rxjs';
import { ExamResult } from '../../models/exam';
import { ExamService } from '../../services/exam.service';
import { getApiErrorMessage } from '../../services/api-error.util';

@Component({
  selector: 'app-exam-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './exam-list.component.html',
  styleUrl: './exam-list.component.css'
})
export class ExamListComponent implements OnInit {
  private readonly examService = inject(ExamService);

  exams: ExamResult[] = [];
  isLoading = false;
  errorMessage = '';
  expandedMasterId: number | null = null;
  lastUpdated: Date | null = null;

  ngOnInit(): void {
    this.loadExams();
  }

  get passedCount(): number {
    return this.exams.filter(exam => exam.passOrFail === 'PASS').length;
  }

  get failedCount(): number {
    return this.exams.filter(exam => exam.passOrFail === 'FAIL').length;
  }

  loadExams(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.examService.getAll()
      .pipe(
        take(1),
        finalize(() => this.isLoading = false)
      )
      .subscribe({
        next: exams => {
          this.exams = this.sortNewestFirst(exams);
          this.lastUpdated = new Date();

          if (this.expandedMasterId !== null
              && !this.exams.some(exam => exam.masterId === this.expandedMasterId)) {
            this.expandedMasterId = null;
          }
        },
        error: error => {
          this.errorMessage = getApiErrorMessage(
            error,
            'Unable to load saved exam results.'
          );
        }
      });
  }

  upsertExam(savedExam: ExamResult): void {
    this.exams = this.sortNewestFirst([
      savedExam,
      ...this.exams.filter(exam => exam.masterId !== savedExam.masterId)
    ]);
    this.expandedMasterId = savedExam.masterId;
    this.lastUpdated = new Date();
    this.errorMessage = '';
  }

  toggleDetails(masterId: number): void {
    this.expandedMasterId = this.expandedMasterId === masterId
      ? null
      : masterId;
  }

  trackByMasterId(_index: number, exam: ExamResult): number {
    return exam.masterId;
  }

  private sortNewestFirst(exams: ExamResult[]): ExamResult[] {
    return [...exams].sort((left, right) =>
      new Date(right.createTime).getTime() - new Date(left.createTime).getTime()
      || right.masterId - left.masterId
    );
  }
}
