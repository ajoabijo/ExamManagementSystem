import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Subject } from '../models/subject';

@Injectable({ providedIn: 'root' })
export class SubjectService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiBaseUrl}/subjects`;

  search(search = ''): Observable<Subject[]> {
    const trimmed = search.trim();
    const params = trimmed
      ? new HttpParams().set('search', trimmed)
      : undefined;

    return this.http.get<Subject[]>(this.apiUrl, { params });
  }
}
