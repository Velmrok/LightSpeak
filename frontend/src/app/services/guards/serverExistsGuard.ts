import { CanActivateFn, RedirectCommand, Router } from "@angular/router";
import { ServersService } from "../servers-service";
import { inject } from "@angular/core/primitives/di";
import { map } from "rxjs/internal/operators/map";
import { catchError } from "rxjs/internal/operators/catchError";
import { of, throwError } from "rxjs";
import { HttpErrorResponse } from "@angular/common/http";

export const serverExistsGuard: CanActivateFn = (route) => {
    const serverId = route.paramMap.get('serverId')!;
    const servers = inject(ServersService);
    const router = inject(Router);

    return servers.loadServerDetails(serverId).pipe(
        map(() => true),
        catchError((err: HttpErrorResponse) => {
            if (err.status === 404) {
                return of(new RedirectCommand(router.parseUrl('/not-found'), { skipLocationChange: true }));
            }
            
return throwError(() => err);
        })
    );
};