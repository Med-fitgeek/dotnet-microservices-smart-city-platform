import { Component, Input } from '@angular/core';
import { IconComponent } from '../icon/icon';

@Component({
  selector: 'sc-empty-state',
  standalone: true,
  imports: [IconComponent],
  template: `
    <div class="empty-state">
      <div class="empty-icon">
        <sc-icon [name]="icon" [size]="28" />
      </div>
      <p class="empty-title">{{ title }}</p>
      @if (description) {
        <p class="empty-description">{{ description }}</p>
      }
      <ng-content></ng-content>
    </div>
  `,
  styleUrl: './empty-state.scss',
})
export class EmptyStateComponent {
  @Input() icon = 'inbox';
  @Input() title = 'Nothing here yet';
  @Input() description?: string;
}
