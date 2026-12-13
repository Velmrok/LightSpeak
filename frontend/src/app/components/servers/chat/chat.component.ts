import { Component, computed, inject, input } from '@angular/core';
import {ChannelSummary } from '../../../models/server';
import { MessageListComponent } from './message-list/message-list.component';
import { ChatInputComponent } from '../../chat-input/chat-input.component';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { Dialog } from '@angular/cdk/dialog';
import { ChannelCreateFormComponent, ChannelCreateFormData } from '../channel-create-form/channel-create-form.component';
import { ServersService } from '../../../services/servers-service';

@Component({
  imports: [MessageListComponent, ChatInputComponent, TranslocoDirective],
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
  private t = inject(TranslocoService);
    protected perms = computed(() => this.serversService.permissionsFor(this.serverId()));
  protected canWrite = computed(() => this.perms().has('WriteOnChannel'));


  protected placeholder = computed(() =>
  this.canWrite()
    ? { key: 'servers.chatInputPlaceholder', params: { channel: this.channelSummary()!.name } }
    : { key: 'servers.noWritePermission', params: {} },
);

}
