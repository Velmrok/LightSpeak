import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { ToastService } from "../toast.service";
import { catchError, of, switchMap, take, throwError, timeout } from "rxjs";
import {  TranslocoService } from "@jsverse/transloco";
import { isErrorResponse } from "../../models/api.response";


export const toastErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);
  const transloco = inject(TranslocoService);

  return next(req).pipe(
    timeout(3000), // DEBUG SMALL VALUE
    catchError((err: HttpErrorResponse) => {
      if (err.status !== 401 && err.status !== 403 && err.status !== 404) {
        const messageKey = isErrorResponse(err.error) ? `errors.${err.error.code}` : 'errors.default';
        transloco.selectTranslate<string>(messageKey).pipe(
          take(1),
          switchMap((message) => message === messageKey
            ? transloco.selectTranslate<string>('errors.default').pipe(take(1))
            : of(message)),
        ).subscribe((message) => toast.error(message));
      }

      return throwError(() => err);
    }),
  );

};
