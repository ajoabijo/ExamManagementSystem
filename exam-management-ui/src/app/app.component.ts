import { Component, ViewChild } from '@angular/core';
import { ExamEntryComponent } from './components/exam-entry/exam-entry.component';
import { ExamListComponent } from './components/exam-list/exam-list.component';
import { ExamResult } from './models/exam';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [ExamEntryComponent, ExamListComponent],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  @ViewChild(ExamListComponent) private examList?: ExamListComponent;

  onExamSaved(savedExam: ExamResult): void {
    this.examList?.upsertExam(savedExam);
  }
}
