import { CanActivateFn, Router } from "@angular/router";
import { inject } from "@angular/core";
import { TranslocoService } from "@jsverse/transloco";
import { catchError, map, take } from "rxjs";
import { ServersService } from "../servers-service";
import { ToastService } from "../toast.service";

export const inviteGuard: CanActivateFn = (route) => {
  const servers = inject(ServersService);
  const router = inject(Router);
  const toast = inject(ToastService);
  const transloco = inject(TranslocoService);
  const code = route.queryParamMap.get('code');
  if (!code) return router.createUrlTree(['/home']);

  return servers.join(code).pipe(
    map((serverId) => router.createUrlTree(['/servers', serverId])),
    catchError(() => transloco.selectTranslate<string>('invites.join.error').pipe(
      take(1),
      map((message) => {
        toast.error(message);

        return router.createUrlTree(['/home']);
      }),
    )),
  );
};
