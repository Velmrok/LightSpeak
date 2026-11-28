import { Component, inject, input } from '@angular/core';
import {  ChannelListComponent } from '../../components/servers/channel-list/channel-list.component';
import { ServersService } from '../../services/servers-service';
import { rxResource } from '@angular/core/rxjs-interop';

@Component({
  imports: [ChannelListComponent],
  selector: 'app-server-page',
  styleUrl: './server-page.scss',
  templateUrl: './server-page.html',
})
export class ServerPage {
  protected serverId = input.required<string>();
  private serversService = inject(ServersService);

  public details = rxResource({
    params: () => this.serverId(),
    stream: ({ params: id }) => this.serversService.getServerDetails(id),
  });
}
