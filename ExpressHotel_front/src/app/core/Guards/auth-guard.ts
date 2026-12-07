import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, of } from 'rxjs';
import { AuthService } from '../Services/auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.IsAuthenticated()) {
    return true;
  }

  const refreshToken = authService.GetRefreshToken();
  if (refreshToken) {
    return authService.RotateToken(refreshToken).pipe(
      map(response => {
        if (response.status && response.data?.accessToken) {
          return true;
        }
        authService.Logout(false);
        return router.createUrlTree(['/login'], {
          queryParams: { returnUrl: state.url },
        });
      }),
      catchError(() => {
        authService.Logout(false);
        return of(
          router.createUrlTree(['/login'], {
            queryParams: { returnUrl: state.url },
          })
        );
      })
    );
  }

  return router.createUrlTree(['/login'], {
    queryParams: { returnUrl: state.url },
  });
};
