import { Component, input, output } from '@angular/core';
import { ChannelMessage } from '../../models/server';
import { MessageListComponent } from '../message-list/message-list.component';
import { ChatInputComponent } from '../chat-input/chat-input.component';

@Component({
  imports: [MessageListComponent, ChatInputComponent],
  selector: 'app-chat-view',
  styleUrl: './chat-view.component.scss',
  templateUrl: './chat-view.component.html',
})
export class ChatViewComponent {
   public readonly channelId = input.required<string>();
  public readonly canWrite = input.required<boolean>();
  public readonly placeholder = input.required<string>();
  public readonly sent = output<ChannelMessage>();
}
