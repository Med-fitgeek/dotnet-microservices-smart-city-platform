import { Component, OnInit, computed, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AlertService } from '../../../../core/services/alert.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { Alert, AlertSeverity } from '../../../../core/models/alert.model';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state';
import { IconComponent } from '../../../../shared/components/icon/icon';
import { RelativeTimePipe } from '../../../../shared/pipes/relative-time.pipe';
import { AlertTypeLabelPipe } from '../../../../shared/pipes/alert-type-label.pipe';

type SeverityFilter = 'all' | AlertSeverity;

@Component({
  selector: 'app-alert-list',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    StatusBadgeComponent,
    EmptyStateComponent,
    IconComponent,
    RelativeTimePipe,
    AlertTypeLabelPipe,
  ],
  templateUrl: './alert-list.html',
  styleUrl: '../../dashboard-pages.scss',
})
export class AlertListComponent implements OnInit {
  isLoading = signal(true);
  alerts = signal<Alert[]>([]);
  severityFilter = signal<SeverityFilter>('all');
  showAcknowledged = signal(false);

  severityOptions: SeverityFilter[] = ['all', 'Critical', 'High', 'Medium', 'Low'];

  filteredAlerts = computed(() => {
    let list = this.alerts();

    if (!this.showAcknowledged()) {
      list = list.filter((a) => !a.acknowledged);
    }

    const severity = this.severityFilter();
    if (severity !== 'all') {
      list = list.filter((a) => a.severity === severity);
    }

    return list;
  });

  constructor(
    private readonly alertService: AlertService,
    private readonly notifications: NotificationService
  ) {}

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    this.isLoading.set(true);
    this.alertService.getAll().subscribe({
      next: (alerts) => {
        this.alerts.set(alerts);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  acknowledge(alert: Alert): void {
    this.alertService.acknowledge(alert.id).subscribe({
      next: () => {
        this.notifications.success('Alert acknowledged.');
        this.load();
      },
    });
  }
}
