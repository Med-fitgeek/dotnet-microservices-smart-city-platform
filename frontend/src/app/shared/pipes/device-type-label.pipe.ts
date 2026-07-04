import { Pipe, PipeTransform } from '@angular/core';
import { DEVICE_TYPE_LABELS, DeviceType } from '../../core/models/device.model';

@Pipe({ name: 'deviceTypeLabel', standalone: true })
export class DeviceTypeLabelPipe implements PipeTransform {
  transform(value: DeviceType): string {
    return DEVICE_TYPE_LABELS[value] ?? value;
  }
}
