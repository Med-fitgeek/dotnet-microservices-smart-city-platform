import { Injectable } from '@angular/core';
import { TokenResponse } from '../models/auth.model';

const ACCESS_TOKEN_KEY = 'smart-city.access-token';
const REFRESH_TOKEN_KEY = 'smart-city.refresh-token';

/**
 * Encapsule le stockage des tokens dans localStorage.
 *
 * Choix assumé : localStorage plutôt que sessionStorage, pour que la session
 * survive à la fermeture de l'onglet — comportement attendu pour un dashboard
 * opérationnel consulté au fil de la journée. Contrepartie : exposition XSS
 * plus large qu'un cookie httpOnly ; à discuter si le frontend est un jour
 * servi depuis un domaine différent du Gateway.
 */
@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  save(tokens: TokenResponse): void {
    localStorage.setItem(ACCESS_TOKEN_KEY, tokens.accessToken);
    localStorage.setItem(REFRESH_TOKEN_KEY, tokens.refreshToken);
  }

  getAccessToken(): string | null {
    return localStorage.getItem(ACCESS_TOKEN_KEY);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(REFRESH_TOKEN_KEY);
  }

  clear(): void {
    localStorage.removeItem(ACCESS_TOKEN_KEY);
    localStorage.removeItem(REFRESH_TOKEN_KEY);
  }
}
