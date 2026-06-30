import { Component, Input, computed } from '@angular/core';

export type BadgeTone = 'success' | 'warning' | 'danger' | 'info' | 'neutral';

const TONE_BY_VALUE: Record<string, BadgeTone> = {
  // Device status
  Active: 'success',
  Inactive: 'neutral',
  Maintenance: 'warning',
  // Monitoring status
  ONLINE: 'success',
  OFFLINE: 'danger',
  // Alert severity
  Low: 'info',
  Medium: 'warning',
  High: 'danger',
  Critical: 'danger',
};

@Component({
  selector: 'sc-status-badge',
  standalone: true,
  template: `
    <span class="badge" [class]="'tone-' + tone()">
      <span class="dot"></span>
      {{ label }}
    </span>
  `,
  styleUrl: './status-badge.scss',
})
export class StatusBadgeComponent {
  @Input() label = '';
  /** Si non fourni, la tonalité est déduite de `label` via la table de correspondance ci-dessus. */
  @Input() forceTone?: BadgeTone;

  tone = computed<BadgeTone>(() => this.forceTone ?? TONE_BY_VALUE[this.label] ?? 'neutral');
}
