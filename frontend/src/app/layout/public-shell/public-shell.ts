import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { IconComponent } from '../../shared/components/icon/icon';

@Component({
  selector: 'app-public-shell',
  standalone: true,
  imports: [RouterOutlet, RouterLink, IconComponent],
  template: `
    <div class="public-shell">
      <header class="public-topbar">
        <a routerLink="/" class="brand">
          <sc-icon name="shield" [size]="20" />
          <span>Smart City Platform</span>
        </a>
        <nav class="public-nav">
          <a routerLink="/login" class="btn btn-ghost">Sign in</a>
          <a routerLink="/register" class="btn btn-primary">Get started</a>
        </nav>
      </header>
      <main class="public-content">
        <router-outlet />
      </main>
    </div>
  `,
  styleUrl: './public-shell.scss',
})
export class PublicShellComponent {}
