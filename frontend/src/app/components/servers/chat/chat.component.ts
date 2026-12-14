import { Component, computed, inject, input } from '@angular/core';
import {ChannelSummary } from '../../../models/server';
import { TranslocoDirective } from '@jsverse/transloco';
import { Dialog } from '@angular/cdk/dialog';
import { ChannelCreateFormComponent, ChannelCreateFormData } from '../channel-create-form/channel-create-form.component';
import { ServersService } from '../../../services/servers-service';
import { ChatViewComponent } from '../../chat-view/chat-view.component';

@Component({
  imports: [TranslocoDirective, ChatViewComponent],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class ChatComponent {
  public channelSummary = input.required<ChannelSummary | null>();

  private dialog = inject(Dialog);
  public serverId = input.required<string>();
  protected open(): void {
    this.dialog.open<boolean, ChannelCreateFormData>(ChannelCreateFormComponent, {
      data: { serverId: this.serverId() },
      backdropClass: 'app-backdrop',
    });
  }
  private serversService = inject(ServersService);
    protected perms = computed(() => this.serversService.permissionsFor(this.serverId()));
  protected canWrite = computed(() => this.perms().has('WriteOnChannel'));


  protected placeholder = computed(() =>
  this.canWrite()
    ? { key: 'servers.chatInputPlaceholder', params: { channel: this.channelSummary()!.name } }
    : { key: 'servers.noWritePermission', params: {} },
);

}
