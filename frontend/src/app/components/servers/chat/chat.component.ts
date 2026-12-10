import { Component, computed, inject, input } from '@angular/core';
import { ChannelService } from '../../../services/channel-service';
import { ServersService } from '../../../services/servers-service';
import { ChannelDetails, ChannelSummary } from '../../../models/server';
import { rxResource } from '@angular/core/rxjs-interop';
import { MessageListComponent } from './message-list/message-list.component';

@Component({
  imports: [MessageListComponent],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class ChatComponent {
  private channelService = inject(ChannelService);
  public channelSummary = input.required<ChannelSummary | null>();

}
