import { CanActivateFn, Router } from "@angular/router";
import { inject } from "@angular/core";
import { AuthService } from "../auth-service";
import { GlobalRole } from "../../models/user";

export const roleGuard = (...roles: GlobalRole[]): CanActivateFn => () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return auth.hasRole(...roles) ? true : router.createUrlTree(['/']);
};
