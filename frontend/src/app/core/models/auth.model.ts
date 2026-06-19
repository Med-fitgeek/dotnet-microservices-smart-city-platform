export type AppRole = 'CITY_ADMIN' | 'TECHNICIAN' | 'OPERATOR' | 'VIEWER';

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface TokenResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  tokenType: string;
}

/** Extrait exploitable du payload JWT (claims Keycloak). */
export interface AuthenticatedUser {
  username: string;
  email?: string;
  roles: AppRole[];
  expiresAt: number; // epoch seconds
}
