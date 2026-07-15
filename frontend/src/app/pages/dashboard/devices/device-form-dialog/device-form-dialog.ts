import { Component, EventEmitter, Input, Output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DeviceService } from '../../../../core/services/device.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { CreateDeviceRequest, DEVICE_TYPES, Device } from '../../../../core/models/device.model';
import { DeviceTypeLabelPipe } from '../../../../shared/pipes/device-type-label.pipe';
import { IconComponent } from '../../../../shared/components/icon/icon';

@Component({
  selector: 'app-device-form-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule, DeviceTypeLabelPipe, IconComponent],
  templateUrl: './device-form-dialog.html',
  styleUrl: './device-form-dialog.scss',
})
export class DeviceFormDialogComponent {
  @Input() open = false;
  @Output() closed = new EventEmitter<void>();
  @Output() created = new EventEmitter<Device>();

  deviceTypes = DEVICE_TYPES;
  isSubmitting = signal(false);
  errorMessage = signal<string | null>(null);

  form: CreateDeviceRequest = {
    name: '',
    type: 'TemperatureSensor',
    location: '',
    firmwareVersion: '1.0.0',
  };

  constructor(
    private readonly deviceService: DeviceService,
    private readonly notifications: NotificationService
  ) {}

  close(): void {
    this.errorMessage.set(null);
    this.closed.emit();
  }

  submit(): void {
    if (!this.form.name || !this.form.location || !this.form.firmwareVersion) {
      this.errorMessage.set('Please fill in every field.');
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    this.deviceService.register(this.form).subscribe({
      next: (device) => {
        this.notifications.success(`Device "${device.name}" registered.`);
        this.isSubmitting.set(false);
        this.created.emit(device);
        this.resetForm();
      },
      error: () => {
        this.isSubmitting.set(false);
        this.errorMessage.set('Could not register this device. Please try again.');
      },
    });
  }

  private resetForm(): void {
    this.form = { name: '', type: 'TemperatureSensor', location: '', firmwareVersion: '1.0.0' };
  }
}
