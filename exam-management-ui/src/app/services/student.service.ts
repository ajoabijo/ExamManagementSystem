import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Student } from '../models/student';

@Injectable({ providedIn: 'root' })
export class StudentService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/students`;

  search(search = ''): Observable<Student[]> {
    const trimmed = search.trim();
    const params = trimmed
      ? new HttpParams().set('search', trimmed)
      : undefined;

    return this.http.get<Student[]>(this.apiUrl, { params });
  }
}
