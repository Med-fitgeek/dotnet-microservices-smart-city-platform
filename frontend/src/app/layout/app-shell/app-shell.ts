import { Component, computed } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet, Router } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { IconComponent } from '../../shared/components/icon/icon';
import { ToastContainerComponent } from '../../shared/components/toast/toast-container';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog';

interface NavItem {
  label: string;
  path: string;
  icon: string;
}

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    IconComponent,
    ToastContainerComponent,
    ConfirmDialogComponent,
  ],
  template: `
    <div class="shell">
      <aside class="sidebar">
        <a routerLink="/app/overview" class="brand">
          <sc-icon name="shield" [size]="20" />
          <span>Smart City</span>
        </a>

        <nav class="nav">
          @for (item of navItems; track item.path) {
            <a
              [routerLink]="item.path"
              routerLinkActive="active"
              [routerLinkActiveOptions]="{ exact: false }"
              class="nav-item"
            >
              <sc-icon [name]="item.icon" [size]="18" />
              <span>{{ item.label }}</span>
            </a>
          }
        </nav>

        <div class="sidebar-footer">
          <div class="user-chip">
            <div class="user-avatar">{{ initials() }}</div>
            <div class="user-meta">
              <span class="user-name">{{ auth.currentUser()?.username }}</span>
              <span class="user-role">{{ primaryRole() }}</span>
            </div>
          </div>
          <button class="logout-btn" (click)="logout()" title="Log out">
            <sc-icon name="log-out" [size]="18" />
          </button>
        </div>
      </aside>

      <div class="main-column">
        <main class="content">
          <router-outlet />
        </main>
      </div>
    </div>

    <sc-toast-container />
    <sc-confirm-dialog />
  `,
  styleUrl: './app-shell.scss',
})
export class AppShellComponent {
  constructor(
    public readonly auth: AuthService,
    private readonly router: Router
  ) {}

  navItems: NavItem[] = [
    { label: 'Overview', path: '/app/overview', icon: 'layout-dashboard' },
    { label: 'Devices', path: '/app/devices', icon: 'cpu' },
    { label: 'Monitoring', path: '/app/monitoring', icon: 'activity' },
    { label: 'Alerts', path: '/app/alerts', icon: 'bell' },
  ];

  initials = computed(() => {
    const username = this.auth.currentUser()?.username ?? '?';
    return username.slice(0, 2).toUpperCase();
  });

  primaryRole = computed(() => {
    const roles = this.auth.roles();
    if (roles.includes('CITY_ADMIN')) return 'City Admin';
    if (roles.includes('TECHNICIAN')) return 'Technician';
    if (roles.includes('OPERATOR')) return 'Operator';
    return 'Viewer';
  });

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
