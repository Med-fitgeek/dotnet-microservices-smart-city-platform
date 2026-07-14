import { Component, OnInit, computed, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DeviceService } from '../../../../core/services/device.service';
import { MonitoringService } from '../../../../core/services/monitoring.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { AuthService } from '../../../../core/services/auth.service';
import { ConfirmDialogService } from '../../../../shared/components/confirm-dialog/confirm-dialog.service';
import { Device } from '../../../../core/models/device.model';
import { MonitoredDevice } from '../../../../core/models/monitoring.model';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state';
import { IconComponent } from '../../../../shared/components/icon/icon';
import { DeviceTypeLabelPipe } from '../../../../shared/pipes/device-type-label.pipe';
import { RelativeTimePipe } from '../../../../shared/pipes/relative-time.pipe';
import { DeviceFormDialogComponent } from '../device-form-dialog/device-form-dialog';

interface DeviceRow extends Device {
  monitoring?: MonitoredDevice;
}

@Component({
  selector: 'app-device-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    StatusBadgeComponent,
    EmptyStateComponent,
    IconComponent,
    DeviceTypeLabelPipe,
    RelativeTimePipe,
    DeviceFormDialogComponent,
  ],
  templateUrl: './device-list.html',
  styleUrl: '../../dashboard-pages.scss',
})
export class DeviceListComponent implements OnInit {
  isLoading = signal(true);
  devices = signal<DeviceRow[]>([]);
  searchTerm = signal('');
  isFormOpen = signal(false);

  filteredDevices = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    if (!term) return this.devices();
    return this.devices().filter(
      (d) => d.name.toLowerCase().includes(term) || d.location.toLowerCase().includes(term)
    );
  });

  constructor(
    private readonly deviceService: DeviceService,
    private readonly monitoringService: MonitoringService,
    private readonly notifications: NotificationService,
    private readonly confirmDialog: ConfirmDialogService,
    public readonly auth: AuthService
  ) {}

  ngOnInit(): void {
    this.loadMonitoredDevices();
  }

  private loadMonitoredDevices(): void {
    this.isLoading.set(true);
    this.monitoringService.getMonitoredDevices(0, 100).subscribe({
      next: (page) => {
        // NB: la plateforme n'expose pas encore de "GET /api/devices" listant tous les devices ;
        // on dérive donc la liste affichée de la vue monitoring, qui est alimentée par
        // DeviceCreatedEvent et reflète fidèlement le registre de devices.
        const rows: DeviceRow[] = page.items.map((m) => ({
          id: m.deviceId,
          name: `Device ${m.deviceId.slice(0, 8)}`,
          type: 'TemperatureSensor',
          status: m.status === 'ONLINE' ? 'Active' : 'Inactive',
          location: '—',
          firmwareVersion: '—',
          createdAt: m.createdAt,
          monitoring: m,
        }));
        this.devices.set(rows);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openCreateDialog(): void {
    this.isFormOpen.set(true);
  }

  onDeviceCreated(): void {
    this.isFormOpen.set(false);
    this.loadMonitoredDevices();
  }

  deactivate(device: DeviceRow): void {
    this.confirmDialog
      .confirm({
        title: 'Deactivate device?',
        message: `"${device.name}" will stop being considered active. This can be reversed later by an administrator.`,
        confirmLabel: 'Deactivate',
        tone: 'danger',
      })
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deviceService.deactivate(device.id).subscribe({
          next: () => {
            this.notifications.success(`"${device.name}" deactivated.`);
            this.loadMonitoredDevices();
          },
        });
      });
  }
}
