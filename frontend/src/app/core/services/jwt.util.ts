import { AppRole, AuthenticatedUser } from '../models/auth.model';

/**
 * Décodage "à la main" du payload JWT (base64url), sans dépendance externe.
 * Suffisant ici : on ne fait pas de vérification de signature côté client
 * (elle n'a aucune valeur de sécurité dans un navigateur) — uniquement de la
 * lecture de claims pour piloter l'UI (rôles, expiration).
 */
function decodeJwtPayload(token: string): Record<string, unknown> {
  const base64Url = token.split('.')[1];
  const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
  const json = decodeURIComponent(
    atob(base64)
      .split('')
      .map((c) => '%' + c.charCodeAt(0).toString(16).padStart(2, '0'))
      .join('')
  );
  return JSON.parse(json);
}

export function parseAuthenticatedUser(accessToken: string): AuthenticatedUser {
  const payload = decodeJwtPayload(accessToken);

  const realmAccess = payload['realm_access'] as { roles?: string[] } | undefined;
  const roles = (realmAccess?.roles ?? []).filter((r): r is AppRole =>
    ['CITY_ADMIN', 'TECHNICIAN', 'OPERATOR', 'VIEWER'].includes(r)
  );

  return {
    username: (payload['preferred_username'] as string) ?? 'unknown',
    email: payload['email'] as string | undefined,
    roles,
    expiresAt: payload['exp'] as number,
  };
}
