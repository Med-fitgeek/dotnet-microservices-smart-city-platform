import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { NotificationService } from '../services/notification.service';

/**
 * Traduit les erreurs HTTP (notamment les ProblemDetails renvoyés par le backend)
 * en toast utilisateur, sans dupliquer cette logique dans chaque composant.
 * Les 401 sont volontairement ignorées ici : déjà gérées par authInterceptor.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const notifications = inject(NotificationService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        return throwError(() => error);
      }

      const detail =
        (error.error && typeof error.error === 'object' && 'detail' in error.error
          ? (error.error as { detail?: string }).detail
          : undefined) ?? error.message ?? 'Unexpected error';

      notifications.error(detail);
      return throwError(() => error);
    })
  );
};
