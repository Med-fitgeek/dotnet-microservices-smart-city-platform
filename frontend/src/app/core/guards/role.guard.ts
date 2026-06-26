import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AppRole } from '../models/auth.model';
import { AuthService } from '../services/auth.service';

/**
 * Guard factory paramétrable par rôle, utilisée en config de route via `data: { roles: [...] }`.
 * Exemple: { path: 'devices/new', canActivate: [roleGuard], data: { roles: ['CITY_ADMIN', 'TECHNICIAN'] } }
 */
export const roleGuard: CanActivateFn = (route) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const requiredRoles = (route.data['roles'] as AppRole[]) ?? [];

  if (requiredRoles.length === 0 || auth.hasRole(...requiredRoles)) {
    return true;
  }

  router.navigate(['/app/overview']);
  return false;
};
