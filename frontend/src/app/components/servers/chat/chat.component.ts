import { Component, inject, input } from '@angular/core';
import { ChannelService } from '../../../services/channel-service';
import {ChannelSummary } from '../../../models/server';
import { MessageListComponent } from './message-list/message-list.component';
import { ChatInputComponent } from '../../chat-input/chat-input.component';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  imports: [MessageListComponent, ChatInputComponent, TranslocoDirective],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class ChatComponent {
  private channelService = inject(ChannelService);
  public channelSummary = input.required<ChannelSummary | null>();

}
