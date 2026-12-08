import { Component, computed, inject, input, signal } from '@angular/core';
import {  ChannelListComponent } from '../../components/servers/channel-list/channel-list.component';
import { ServersService } from '../../services/servers-service';
import { rxResource } from '@angular/core/rxjs-interop';
import { ChatComponent } from '../../components/servers/chat/chat.component';
import { MembersComponent } from '../../components/servers/members/members.component';
import { ChannelService } from '../../services/channel-service';

@Component({
  imports: [ChannelListComponent, ChatComponent, MembersComponent],
  selector: 'app-server-page',
  styleUrl: './server-page.scss',
  templateUrl: './server-page.html',
})
export class ServerPage {
  protected serverId = input.required<string>();
  private channelService = inject(ChannelService);
  private serversService = inject(ServersService);
  protected selectedChannelId = computed(() => this.serversService.getSelectedChannel(this.serverId()));
  
  protected selectedChannelSummary = computed(() => {
    const id = this.selectedChannelId();
    return this.details.value()?.channels.find((c) => c.id === id) ?? null;
  });

  public details = rxResource({
    params: () => this.serverId(),
    stream: ({ params: id }) => this.serversService.getServerDetails(id),
  });

}
