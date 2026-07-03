import { Component, inject } from '@angular/core';
import { ConfirmDialogService } from './confirm-dialog.service';

@Component({
  selector: 'sc-confirm-dialog',
  standalone: true,
  template: `
    @if (state().open) {
      <div class="dialog-overlay" (click)="cancel()">
        <div class="dialog-panel" (click)="$event.stopPropagation()">
          <h3>{{ state().title }}</h3>
          <p>{{ state().message }}</p>
          <div class="dialog-actions">
            <button class="btn btn-ghost" (click)="cancel()">
              {{ state().cancelLabel ?? 'Cancel' }}
            </button>
            <button
              class="btn"
              [class.btn-danger]="state().tone === 'danger'"
              [class.btn-primary]="state().tone !== 'danger'"
              (click)="confirm()"
            >
              {{ state().confirmLabel ?? 'Confirm' }}
            </button>
          </div>
        </div>
      </div>
    }
  `,
  styleUrl: './confirm-dialog.scss',
})
export class ConfirmDialogComponent {
  private readonly dialogService = inject(ConfirmDialogService);

  state = this.dialogService.state;

  confirm(): void {
    this.dialogService.resolve(true);
  }

  cancel(): void {
    this.dialogService.resolve(false);
  }
}
