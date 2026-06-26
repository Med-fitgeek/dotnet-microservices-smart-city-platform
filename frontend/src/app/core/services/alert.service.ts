import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Alert } from '../models/alert.model';

@Injectable({ providedIn: 'root' })
export class AlertService {
  private readonly baseUrl = `${environment.apiBaseUrl}/alerts`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<Alert[]> {
    return this.http.get<Alert[]>(this.baseUrl);
  }

  getActive(): Observable<Alert[]> {
    return this.http.get<Alert[]>(`${this.baseUrl}/active`);
  }

  acknowledge(id: string): Observable<Alert> {
    return this.http.patch<Alert>(`${this.baseUrl}/${id}/acknowledge`, {});
  }
}
