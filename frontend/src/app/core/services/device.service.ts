import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateDeviceRequest, Device } from '../models/device.model';

@Injectable({ providedIn: 'root' })
export class DeviceService {
  private readonly baseUrl = `${environment.apiBaseUrl}/devices`;

  constructor(private readonly http: HttpClient) {}

  register(request: CreateDeviceRequest): Observable<Device> {
    return this.http.post<Device>(this.baseUrl, request);
  }

  getById(id: string): Observable<Device> {
    return this.http.get<Device>(`${this.baseUrl}/${id}`);
  }

  deactivate(id: string): Observable<Device> {
    return this.http.patch<Device>(`${this.baseUrl}/${id}/deactivate`, {});
  }
}
