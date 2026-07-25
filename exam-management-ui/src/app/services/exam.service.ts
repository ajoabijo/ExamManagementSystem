import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { environment } from '../../environments/environment';
import { ExamCreateRequest, ExamResult } from '../models/exam';

type DotNetCollection<T> = T[] | { $values: T[] };

@Injectable({ providedIn: 'root' })
export class ExamService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/exams`;

  getAll(): Observable<ExamResult[]> {
    return this.http
      .get<DotNetCollection<ExamResult>>(this.apiUrl)
      .pipe(map(response => Array.isArray(response) ? response : response.$values ?? []));
  }

  create(request: ExamCreateRequest): Observable<ExamResult> {
    return this.http.post<ExamResult>(this.apiUrl, request);
  }
}
