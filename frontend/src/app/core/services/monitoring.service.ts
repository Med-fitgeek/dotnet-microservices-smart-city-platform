import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MonitoredDevice, PagedResult, SensorReading } from '../models/monitoring.model';

@Injectable({ providedIn: 'root' })
export class MonitoringService {
  private readonly baseUrl = `${environment.apiBaseUrl}/monitoring`;

  constructor(private readonly http: HttpClient) {}

  getMonitoredDevices(page = 0, pageSize = 20): Observable<PagedResult<MonitoredDevice>> {
    return this.http.get<PagedResult<MonitoredDevice>>(this.baseUrl, {
      params: { page, size: pageSize },
    });
  }

  getMonitoredDeviceById(id: string): Observable<MonitoredDevice> {
    return this.http.get<MonitoredDevice>(`${this.baseUrl}/${id}`);
  }

  getReadingsForDevice(deviceId: string): Observable<SensorReading[]> {
    return this.http.get<SensorReading[]>(`${this.baseUrl}/readings/${deviceId}`);
  }
}
