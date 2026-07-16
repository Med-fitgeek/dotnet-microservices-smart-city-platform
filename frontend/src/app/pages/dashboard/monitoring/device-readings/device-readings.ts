import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MonitoringService } from '../../../../core/services/monitoring.service';
import { SensorReading } from '../../../../core/models/monitoring.model';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state';
import { IconComponent } from '../../../../shared/components/icon/icon';
import { RelativeTimePipe } from '../../../../shared/pipes/relative-time.pipe';

@Component({
  selector: 'app-device-readings',
  standalone: true,
  imports: [CommonModule, RouterLink, EmptyStateComponent, IconComponent, RelativeTimePipe],
  templateUrl: './device-readings.html',
  styleUrl: '../../dashboard-pages.scss',
})
export class DeviceReadingsComponent implements OnInit {
  isLoading = signal(true);
  deviceId = signal('');
  readings = signal<SensorReading[]>([]);

  constructor(
    private readonly route: ActivatedRoute,
    private readonly monitoringService: MonitoringService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('deviceId') ?? '';
    this.deviceId.set(id);

    this.monitoringService.getReadingsForDevice(id).subscribe({
      next: (readings) => {
        this.readings.set(readings);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  /** Hauteur relative (%) pour le mini sparkline de température, calculée sur l'échantillon affiché. */
  barHeight(value: number, all: number[]): number {
    const min = Math.min(...all);
    const max = Math.max(...all);
    if (max === min) return 50;
    return Math.round(((value - min) / (max - min)) * 100);
  }

  get temperatures(): number[] {
    return this.readings().map((r) => r.temperature);
  }
}
