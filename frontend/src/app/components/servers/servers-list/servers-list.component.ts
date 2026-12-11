import { Component,  computed,  inject, input } from '@angular/core';
import { ServerSummary } from '../../../models/server';
import {  ServerAvatarComponent } from './server-avatar/server-avatar.component';
import { ServersAddBtnComponent} from './servers-add-btn/servers-add-btn.component';
import { ServersService } from '../../../services/servers-service';

@Component({
  selector: 'app-servers-list',
  imports: [ServerAvatarComponent,ServersAddBtnComponent],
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
