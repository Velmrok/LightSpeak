import { Component, computed, effect, inject, input } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { ServersService } from '../../../services/servers-service';
import { ChatViewComponent } from '../../chat-view/chat-view.component';
import { ChannelService } from '../../../services/channel-service';

@Component({
  imports: [TranslocoDirective, ChatViewComponent],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class ServerChatComponent {
  private channelService = inject(ChannelService);
  protected channelSummary = computed(() => this.serversService
    .getServerDetails(this.serverId())?.channels
    .find((c) => c.id === this.channelId()) ?? null);

  public serverId = input.required<string>();
  public channelId = input.required<string>();

  private serversService = inject(ServersService);
  protected perms = computed(() => this.serversService.permissionsFor(this.serverId()));
  protected canWrite = computed(() => this.perms().has('WriteOnChannel'));


  protected placeholder = computed(() =>
    this.canWrite()
      ? { key: 'servers.chatInputPlaceholder', params: { channel: this.channelSummary()!.name } }
      : { key: 'servers.noWritePermission', params: {} },
  );
  public constructor() {
    effect(() => this.channelService.selectChannel(this.channelId()));
  }
}
