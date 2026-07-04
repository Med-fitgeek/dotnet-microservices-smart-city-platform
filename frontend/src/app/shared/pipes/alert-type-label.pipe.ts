import { Pipe, PipeTransform } from '@angular/core';
import { ALERT_TYPE_LABELS, AlertType } from '../../core/models/alert.model';

@Pipe({ name: 'alertTypeLabel', standalone: true })
export class AlertTypeLabelPipe implements PipeTransform {
  transform(value: AlertType): string {
    return ALERT_TYPE_LABELS[value] ?? value;
  }
}
