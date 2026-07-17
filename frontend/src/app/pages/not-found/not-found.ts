import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { IconComponent } from '../../shared/components/icon/icon';

@Component({
  selector: 'app-not-found',
  standalone: true,
  imports: [RouterLink, IconComponent],
  template: `
    <div class="not-found">
      <div class="not-found-icon">
        <sc-icon name="wifi-off" [size]="28" />
      </div>
      <h1>404</h1>
      <p>This page doesn't exist, or the sensor moved.</p>
      <a routerLink="/" class="btn btn-primary">Back to home</a>
    </div>
  `,
  styles: [`
    .not-found {
      min-height: 100vh;
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      gap: 12px;
      text-align: center;
      padding: 20px;
    }
    .not-found-icon {
      width: 64px;
      height: 64px;
      border-radius: 50%;
      background: var(--sc-bg-surface-raised);
      color: var(--sc-text-muted);
      display: flex;
      align-items: center;
      justify-content: center;
      margin-bottom: 8px;
    }
    h1 { font-size: 48px; }
    p { color: var(--sc-text-secondary); margin: 0 0 12px; }
  `],
})
export class NotFoundComponent {}
