import { CanActivateFn, Router } from "@angular/router";
import { AuthService } from "../auth-service";
import { inject } from "@angular/core/primitives/di";

export const authGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isLoggedIn()) {
    return true;
  }
  return router.createUrlTree(['/login']);
};