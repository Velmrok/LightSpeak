import { HttpErrorResponse, HttpInterceptorFn } from "@angular/common/http";
import { inject } from "@angular/core";
import { ToastService } from "../toast.service";
import { catchError, throwError, timeout } from "rxjs";
import { TranslocoDirective, TranslocoService } from "@jsverse/transloco";
import { isErrorResponse } from "../../models/api.response";


export const toastErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);
  const transloco = inject(TranslocoService);

  return next(req).pipe(
    timeout(3000), // DEBUG SMALL VALUE
    catchError((err: HttpErrorResponse) => {
      const lang = transloco.getActiveLang();
      
      if (err.status !== 401) {
        let messageKey = 'errors.default';
        if(isErrorResponse(err.error)){
          const hasKey = transloco.getTranslation(lang)[err.error.code] !== undefined
          if(hasKey) messageKey = `errors.${err.error.code}`;
        }
        toast.error(transloco.translate(messageKey))
        
      }
      return throwError(() => err);
    }),
  );
  
};
