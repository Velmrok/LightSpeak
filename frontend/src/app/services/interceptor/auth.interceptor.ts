import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";

import { Router } from "@angular/router";
import { catchError, throwError } from "rxjs";
import { AuthService } from "../auth-service";

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const apiReq = req.clone({ withCredentials: true });

  return next(apiReq).pipe(
    catchError((err: HttpErrorResponse) => {
      const isAuthCall = req.url.endsWith('/me') || req.url.endsWith('/login') || req.url.endsWith('/register');

      if (err.status === 401 && !isAuthCall) {
        auth.clear();
        router.navigate(['/login']);
      }
      
      return throwError(() => err);
    }),
  );
};