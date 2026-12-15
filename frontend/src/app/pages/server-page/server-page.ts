import { Component, computed, inject, input } from '@angular/core';
import {  ChannelListComponent } from '../../components/servers/channel-list/channel-list.component';
import { ServersService } from '../../services/servers-service';
import { rxResource } from '@angular/core/rxjs-interop';
import { ChatComponent } from '../../components/servers/chat/chat.component';
import { MembersComponent } from '../../components/servers/members/members.component';
import { ChannelService } from '../../services/channel-service';
import { HttpErrorResponse } from '@angular/common/http';
import { NotFoundPageComponent } from '../not-found-page/not-found-page.component';
import { RouterOutlet } from '@angular/router';


@Component({
  imports: [ChannelListComponent, ChatComponent, MembersComponent, NotFoundPageComponent, RouterOutlet],
  selector: 'app-server-page',
  styleUrl: './server-page.scss',
  templateUrl: './server-page.html',
})
export class ServerPage {
  protected serverId = input.required<string>();
  private serversService = inject(ServersService);
  private channelService = inject(ChannelService);
  protected selectedChannelId = computed(() => this.channelService.getSelectedChannel(this.serverId()));
  protected server = computed(() => this.serversService.getServerDetails(this.serverId()));
  protected isNotFound = computed(() =>
    (this.details.error() as HttpErrorResponse | undefined)?.status === 404
  );

  protected selectedChannelSummary = computed(() => {
    const id = this.selectedChannelId();
    return this.server()?.channels.find((c) => c.id === id) ?? null;
  });

  public details = rxResource({
    params: () => this.serverId(),
    stream: ({ params: id }) => this.serversService.loadServerDetails(id),
  });

}
