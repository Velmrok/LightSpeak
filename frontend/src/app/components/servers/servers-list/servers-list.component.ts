import { Component,  computed,  inject, input } from '@angular/core';
import { ServerSummary } from '../../../models/server';
import {  ServerAvatarComponent } from './server-avatar/server-avatar.component';
import { ServersAddBtnComponent} from './servers-add-btn/servers-add-btn.component';
import { ServersService } from '../../../services/servers-service';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  selector: 'app-servers-list',
  imports: [ServerAvatarComponent, ServersAddBtnComponent, TranslocoDirective],
  templateUrl: './servers-list.component.html',
  styleUrl: './servers-list.component.scss',
})
export class ServersListComponent {
  private serversService = inject(ServersService);
  

  protected serversList(): ServerSummary[] {
    return this.serversService.getServersSummaryList();
  }
  protected getStatus(): 'ok' | 'error' {
    return this.serversService.getStatus();
  }




  
  

}
