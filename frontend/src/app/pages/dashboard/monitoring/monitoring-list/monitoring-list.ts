import { Component, OnInit, computed, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MonitoringService } from '../../../../core/services/monitoring.service';
import { MonitoredDevice } from '../../../../core/models/monitoring.model';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state';
import { IconComponent } from '../../../../shared/components/icon/icon';
import { RelativeTimePipe } from '../../../../shared/pipes/relative-time.pipe';

@Component({
  selector: 'app-monitoring-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    StatusBadgeComponent,
    EmptyStateComponent,
    IconComponent,
    RelativeTimePipe,
  ],
  templateUrl: './monitoring-list.html',
  styleUrl: '../../dashboard-pages.scss',
})
export class MonitoringListComponent implements OnInit {
  isLoading = signal(true);
  devices = signal<MonitoredDevice[]>([]);
  searchTerm = signal('');

  filteredDevices = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    if (!term) return this.devices();
    return this.devices().filter((d) => d.deviceId.toLowerCase().includes(term));
  });

  constructor(private readonly monitoringService: MonitoringService) {}

  ngOnInit(): void {
    this.monitoringService.getMonitoredDevices(0, 100).subscribe({
      next: (page) => {
        this.devices.set(page.items);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  batteryTone(level: number | null): 'success' | 'warning' | 'danger' {
    if (level === null) return 'success';
    if (level < 15) return 'danger';
    if (level < 35) return 'warning';
    return 'success';
  }
}
