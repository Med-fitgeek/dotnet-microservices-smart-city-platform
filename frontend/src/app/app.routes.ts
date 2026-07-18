import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./layout/public-shell/public-shell').then((m) => m.PublicShellComponent),
    children: [
      {
        path: '',
        loadComponent: () => import('./pages/landing/landing').then((m) => m.LandingComponent),
      },
      {
        path: 'login',
        canActivate: [guestGuard],
        loadComponent: () => import('./pages/auth/login/login').then((m) => m.LoginComponent),
      },
      {
        path: 'register',
        canActivate: [guestGuard],
        loadComponent: () =>
          import('./pages/auth/register/register').then((m) => m.RegisterComponent),
      },
    ],
  },
  {
    path: 'app',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/app-shell/app-shell').then((m) => m.AppShellComponent),
    children: [
      { path: '', redirectTo: 'overview', pathMatch: 'full' },
      {
        path: 'overview',
        loadComponent: () =>
          import('./pages/dashboard/overview/overview').then((m) => m.OverviewComponent),
      },
      {
        path: 'devices',
        loadComponent: () =>
          import('./pages/dashboard/devices/device-list/device-list').then(
            (m) => m.DeviceListComponent
          ),
      },
      {
        path: 'monitoring',
        loadComponent: () =>
          import('./pages/dashboard/monitoring/monitoring-list/monitoring-list').then(
            (m) => m.MonitoringListComponent
          ),
      },
      {
        path: 'monitoring/:deviceId',
        loadComponent: () =>
          import('./pages/dashboard/monitoring/device-readings/device-readings').then(
            (m) => m.DeviceReadingsComponent
          ),
      },
      {
        path: 'alerts',
        loadComponent: () =>
          import('./pages/dashboard/alerts/alert-list/alert-list').then(
            (m) => m.AlertListComponent
          ),
      },
    ],
  },
  {
    path: '**',
    loadComponent: () => import('./pages/not-found/not-found').then((m) => m.NotFoundComponent),
  },
];
