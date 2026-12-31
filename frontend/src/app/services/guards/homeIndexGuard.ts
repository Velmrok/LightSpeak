import { inject } from "@angular/core";
import { CanActivateFn, Router } from "@angular/router";
import { DmService } from "../dm.service";


export const homeIndexGuard: CanActivateFn = () => {
  const last = inject(DmService).getLastChannel();
  
return last ? inject(Router).createUrlTree(['/home/dm', last]) : true;
};