import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { ServersService } from "../servers-service";
import { ChannelService } from "../channel-service";
import { catchError, map, of } from "rxjs";


export const serverIndexGuard: CanActivateFn = (route) => {
  const serverId = route.paramMap.get('serverId')!;
  const servers = inject(ServersService);
  const channels = inject(ChannelService);
  const router = inject(Router);

  return servers.loadServerDetails(serverId).pipe(
    map((details) => {
      const target = channels.lastChannel(serverId) ?? details.channels[0]?.id;
      
return target ? router.createUrlTree(['/servers', serverId, target]) : true;
    }),
    catchError(() => of(true)),
  );
};