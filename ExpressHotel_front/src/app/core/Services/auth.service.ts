import { HttpClient, HttpParams } from '@angular/common/http';
import { computed, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { AuthTokens } from '../../Models/Auth/auth-tokens';
import { LoginRequest } from '../../Models/Auth/login-request.model';
import { RegistrationRequest } from '../../Models/Auth/registration-request.model';
import { UserSession } from '../../Models/Auth/user-session.model';
import { ApiResponse } from '../../Models/Common/api-response.model';

const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  readonly apiUrl = 'https://localhost:7214/api/auth';
  private readonly sessionSignal = signal<UserSession | null>(this.BuildSession());
  readonly session = this.sessionSignal.asReadonly();
  readonly isLoggedIn = computed(() => this.sessionSignal() !== null);
  readonly canManage = computed(() => this.HasAnyRole(['admin', 'manager']));

  constructor(private http: HttpClient, private router: Router) {}

  Login(request: LoginRequest): Observable<ApiResponse<AuthTokens>> {
    return this.http.post<ApiResponse<AuthTokens>>(`${this.apiUrl}/login`, request).pipe(
      tap(response => {
        if (response.status && response.data?.accessToken && response.data.refreshToken) {
          this.SaveTokens(response.data);
        }
      })
    );
  }

  Register(
    request: RegistrationRequest,
    role: 'guest' | 'manager' = 'guest',
    hotelId?: string
  ): Observable<ApiResponse<string>> {
    let params = new HttpParams().set('role', role);
    if (hotelId) {
      params = params.set('hotelId', hotelId);
    }

    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/register`, request, { params });
  }

  RotateToken(refreshToken: string): Observable<ApiResponse<AuthTokens>> {
    return this.http
      .post<ApiResponse<AuthTokens>>(`${this.apiUrl}/rotate`, JSON.stringify(refreshToken), {
        headers: { 'Content-Type': 'application/json' },
      })
      .pipe(
        tap(response => {
          if (response.status && response.data?.accessToken && response.data.refreshToken) {
            this.SaveTokens(response.data);
          }
        })
      );
  }

  ChangeAndConfirmEmail(userId: string, newEmail: string): Observable<void> {
    const params = new HttpParams().set('userId', userId).set('newEmail', newEmail);
    return this.http.put<void>(`${this.apiUrl}/change-email`, null, { params });
  }

  ConfirmEmail(userId: string, token: string): Observable<ApiResponse<string>> {
    const params = new HttpParams().set('userId', userId).set('token', token);
    return this.http.post<ApiResponse<string>>(`${this.apiUrl}/confirm-email`, null, { params });
  }

  Logout(redirectToLogin = true): void {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    this.sessionSignal.set(null);
    if (redirectToLogin) {
      void this.router.navigate(['/login']);
    }
  }

  GetAccessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

  GetRefreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }

  IsAuthenticated(): boolean {
    const token = this.GetAccessToken();
    if (!token) {
      return false;
    }

    const payload = this.DecodeJwt(token);
    if (!payload) {
      return false;
    }

    const exp = Number(payload['exp']);
    return Number.isFinite(exp) && Date.now() < exp * 1000;
  }

  GetUserSession(): UserSession | null {
    return this.sessionSignal() ?? this.BuildSession();
  }

  HasAnyRole(allowedRoles: string[]): boolean {
    const session = this.sessionSignal();
    if (!session) {
      return false;
    }
    return allowedRoles.some(role =>
      session.roles.some(userRole => userRole.toLowerCase() === role.toLowerCase())
    );
  }

  private SaveTokens(tokens: AuthTokens): void {
    localStorage.setItem('accessToken', tokens.accessToken);
    localStorage.setItem('refreshToken', tokens.refreshToken);
    this.sessionSignal.set(this.BuildSession());
  }

  private BuildSession(): UserSession | null {
    const token = this.GetAccessToken();
    if (!token) {
      return null;
    }

    const payload = this.DecodeJwt(token);
    if (!payload || !Number.isFinite(Number(payload['exp'])) || Date.now() >= Number(payload['exp']) * 1000) {
      return null;
    }

    const userId = String(payload['sub'] ?? '');
    const emailRaw = payload['email'];
    const email = typeof emailRaw === 'string' && emailRaw.length > 0 ? emailRaw : null;

    const rawRoles = payload[ROLE_CLAIM] ?? payload['role'];
    const roles = Array.isArray(rawRoles)
      ? rawRoles.map(String)
      : typeof rawRoles === 'string'
        ? [rawRoles]
        : [];

    const initialSource = email || userId || 'U';
    const initials = initialSource.trim().charAt(0).toUpperCase() || 'U';

    return { userId, email, roles, initials };
  }

  private DecodeJwt(token: string): Record<string, unknown> | null {
    try {
      const base64Url = token.split('.')[1];
      if (!base64Url) {
        return null;
      }
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      const json = decodeURIComponent(
        atob(base64)
          .split('')
          .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
          .join('')
      );
      return JSON.parse(json) as Record<string, unknown>;
    } catch {
      return null;
    }
  }
}
