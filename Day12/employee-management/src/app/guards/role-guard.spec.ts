
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth';

export const roleGuard: CanActivateFn = (route, state) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const requiredRole = route.data['role'];
  const userRole = authService.getRole();

  if (!authService.isLoggedIn()) {
    return router.createUrlTree(['/login']);
  }

  if (userRole === requiredRole) {
    return true;
  }

  return router.createUrlTree(['/unauthorized']);
};
