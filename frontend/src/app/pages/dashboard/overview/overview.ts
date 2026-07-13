import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { AlertService } from '../../../core/services/alert.service';
import { MonitoringService } from '../../../core/services/monitoring.service';
import { Alert } from '../../../core/models/alert.model';
import { MonitoredDevice } from '../../../core/models/monitoring.model';
import { StatCardComponent } from '../../../shared/components/stat-card/stat-card';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state';
import { RelativeTimePipe } from '../../../shared/pipes/relative-time.pipe';
import { AlertTypeLabelPipe } from '../../../shared/pipes/alert-type-label.pipe';

@Component({
  selector: 'app-overview',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    StatCardComponent,
    StatusBadgeComponent,
    EmptyStateComponent,
    RelativeTimePipe,
    AlertTypeLabelPipe,
  ],
  templateUrl: './overview.html',
  styleUrl: './overview.scss',
})
export class OverviewComponent implements OnInit {
  isLoading = signal(true);
  monitoredDevices = signal<MonitoredDevice[]>([]);
  activeAlerts = signal<Alert[]>([]);

  totalDevices = signal(0);
  onlineDevices = signal(0);
  offlineDevices = signal(0);

  constructor(
    private readonly monitoringService: MonitoringService,
    private readonly alertService: AlertService
  ) {}

  ngOnInit(): void {
    forkJoin({
      devices: this.monitoringService.getMonitoredDevices(0, 100),
      alerts: this.alertService.getActive(),
    }).subscribe({
      next: ({ devices, alerts }) => {
        this.monitoredDevices.set(devices.items);
        this.totalDevices.set(devices.totalCount);
        this.onlineDevices.set(devices.items.filter((d) => d.status === 'ONLINE').length);
        this.offlineDevices.set(devices.items.filter((d) => d.status !== 'ONLINE').length);
        this.activeAlerts.set(alerts);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
