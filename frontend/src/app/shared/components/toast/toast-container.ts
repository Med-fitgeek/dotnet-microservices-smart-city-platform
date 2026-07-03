import { Component, inject } from '@angular/core';
import { NotificationService } from '../../../core/services/notification.service';
import { IconComponent } from '../icon/icon';

@Component({
  selector: 'sc-toast-container',
  standalone: true,
  imports: [IconComponent],
  template: `
    <div class="toast-stack">
      @for (n of notifications(); track n.id) {
        <div class="toast" [class]="'kind-' + n.kind">
          <sc-icon [name]="iconFor(n.kind)" [size]="18" />
          <span class="toast-message">{{ n.message }}</span>
          <button class="toast-close" (click)="dismiss(n.id)" aria-label="Dismiss">
            <sc-icon name="x" [size]="14" />
          </button>
        </div>
      }
    </div>
  `,
  styleUrl: './toast-container.scss',
})
export class ToastContainerComponent {
  private readonly notificationService = inject(NotificationService);

  notifications = this.notificationService.notifications;

  dismiss(id: number): void {
    this.notificationService.dismiss(id);
  }

  iconFor(kind: string): string {
    switch (kind) {
      case 'success':
        return 'check-circle';
      case 'error':
        return 'x-circle';
      default:
        return 'bell';
    }
  }
}
