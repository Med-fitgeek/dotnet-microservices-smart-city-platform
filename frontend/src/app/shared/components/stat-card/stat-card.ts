import { Component, Input } from '@angular/core';
import { IconComponent } from '../icon/icon';

export type StatTrend = 'up' | 'down' | 'flat';

@Component({
  selector: 'sc-stat-card',
  standalone: true,
  imports: [IconComponent],
  template: `
    <div class="stat-card">
      <div class="stat-icon" [class]="'accent-' + accent">
        <sc-icon [name]="icon" [size]="20" />
      </div>
      <div class="stat-body">
        <p class="stat-label">{{ label }}</p>
        <p class="stat-value">{{ value }}</p>
        @if (hint) {
          <p class="stat-hint">{{ hint }}</p>
        }
      </div>
    </div>
  `,
  styleUrl: './stat-card.scss',
})
export class StatCardComponent {
  @Input() label = '';
  @Input() value: string | number = '';
  @Input() hint?: string;
  @Input() icon = 'activity';
  @Input() accent: 'accent' | 'success' | 'warning' | 'danger' | 'info' = 'accent';
}
