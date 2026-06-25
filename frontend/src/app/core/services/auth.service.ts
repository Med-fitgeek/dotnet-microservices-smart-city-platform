import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { Observable, tap, catchError, throwError, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AppRole,
  AuthenticatedUser,
  LoginRequest,
  RegisterRequest,
  TokenResponse,
} from '../models/auth.model';
import { TokenStorageService } from './token-storage.service';
import { parseAuthenticatedUser } from './jwt.util';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly currentUserSignal = signal<AuthenticatedUser | null>(null);

  /** Utilisateur courant (null si non authentifié). Lecture réactive dans les templates. */
  readonly currentUser = this.currentUserSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.currentUserSignal() !== null);
  readonly roles = computed<AppRole[]>(() => this.currentUserSignal()?.roles ?? []);

  constructor(
    private readonly http: HttpClient,
    private readonly tokenStorage: TokenStorageService
  ) {
    this.restoreSession();
  }

  /** Réhydrate l'utilisateur courant depuis un token déjà stocké (rechargement de page). */
  private restoreSession(): void {
    const token = this.tokenStorage.getAccessToken();
    if (!token) {
      return;
    }

    const user = parseAuthenticatedUser(token);
    const isExpired = user.expiresAt * 1000 < Date.now();
    if (isExpired) {
      this.tokenStorage.clear();
      return;
    }

    this.currentUserSignal.set(user);
  }

  login(request: LoginRequest): Observable<AuthenticatedUser> {
    return this.http.post<TokenResponse>(`${environment.apiBaseUrl}/auth/login`, request).pipe(
      tap((tokens) => this.tokenStorage.save(tokens)),
      map((tokens) => parseAuthenticatedUser(tokens.accessToken)),
      tap((user) => this.currentUserSignal.set(user)),
      catchError((err) => throwError(() => err))
    );
  }

  register(request: RegisterRequest): Observable<AuthenticatedUser> {
    return this.http.post<TokenResponse>(`${environment.apiBaseUrl}/auth/register`, request).pipe(
      tap((tokens) => this.tokenStorage.save(tokens)),
      map((tokens) => parseAuthenticatedUser(tokens.accessToken)),
      tap((user) => this.currentUserSignal.set(user)),
      catchError((err) => throwError(() => err))
    );
  }

  /** Utilisé par l'intercepteur HTTP pour renouveler silencieusement une session expirée. */
  refresh(): Observable<AuthenticatedUser> {
    const refreshToken = this.tokenStorage.getRefreshToken();
    if (!refreshToken) {
      return throwError(() => new Error('No refresh token available'));
    }

    return this.http
      .post<TokenResponse>(`${environment.apiBaseUrl}/auth/refresh`, { refreshToken })
      .pipe(
        tap((tokens) => this.tokenStorage.save(tokens)),
        map((tokens) => parseAuthenticatedUser(tokens.accessToken)),
        tap((user) => this.currentUserSignal.set(user))
      );
  }

  logout(): void {
    this.tokenStorage.clear();
    this.currentUserSignal.set(null);
  }

  hasRole(...roles: AppRole[]): boolean {
    const current = this.roles();
    return roles.some((r) => current.includes(r));
  }

  getAccessToken(): string | null {
    return this.tokenStorage.getAccessToken();
  }
}
