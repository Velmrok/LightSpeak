import { Component, inject, input } from '@angular/core';
import { ChannelService } from '../../../services/channel-service';
import {ChannelSummary } from '../../../models/server';
import { MessageListComponent } from './message-list/message-list.component';
import { ChatInputComponent } from '../../chat-input/chat-input.component';
import { TranslocoDirective } from '@jsverse/transloco';
import { Dialog } from '@angular/cdk/dialog';
import { ChannelCreateFormComponent, ChannelCreateFormData } from '../channel-create-form/channel-create-form.component';

@Component({
  imports: [MessageListComponent, ChatInputComponent, TranslocoDirective],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class ChatComponent {
  private channelService = inject(ChannelService);
  public channelSummary = input.required<ChannelSummary | null>();

  private dialog = inject(Dialog);
  public serverId = input.required<string>();
  protected open(): void {
    this.dialog.open<boolean, ChannelCreateFormData>(ChannelCreateFormComponent, {
      data: { serverId: this.serverId() },
      backdropClass: 'app-backdrop',
    });
  }

}
