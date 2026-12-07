import {
  HttpErrorResponse,
  HttpHandlerFn,
  HttpInterceptorFn,
  HttpRequest,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { BehaviorSubject, catchError, filter, switchMap, take, throwError } from 'rxjs';
import { AuthService } from '../Services/auth.service';

let isRefreshing = false;
const refreshedTokenSubject = new BehaviorSubject<string | null>(null);

function addAuthHeader(req: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
  return req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });
}

export const authInterceptor: HttpInterceptorFn = (req: HttpRequest<unknown>, next: HttpHandlerFn) => {
  const authService = inject(AuthService);
  const isAuthEndpoint =
    req.url.includes('/api/auth/login') ||
    req.url.includes('/api/auth/register') ||
    req.url.includes('/api/auth/rotate');

  const token = authService.GetAccessToken();
  const outgoingReq = token && !isAuthEndpoint ? addAuthHeader(req, token) : req;

  return next(outgoingReq).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401 || isAuthEndpoint) {
        return throwError(() => error);
      }

      const refreshToken = authService.GetRefreshToken();
      if (!refreshToken) {
        authService.Logout();
        return throwError(() => error);
      }

      if (!isRefreshing) {
        isRefreshing = true;
        refreshedTokenSubject.next(null);

        return authService.RotateToken(refreshToken).pipe(
          switchMap(response => {
            isRefreshing = false;
            const newToken = response.data?.accessToken;
            if (!response.status || !newToken) {
              authService.Logout();
              return throwError(() => error);
            }
            refreshedTokenSubject.next(newToken);
            return next(addAuthHeader(req, newToken));
          }),
          catchError(refreshError => {
            isRefreshing = false;
            authService.Logout();
            return throwError(() => refreshError);
          })
        );
      }

      return refreshedTokenSubject.pipe(
        filter((newToken): newToken is string => newToken !== null),
        take(1),
        switchMap(newToken => next(addAuthHeader(req, newToken)))
      );
    })
  );
};
