import { Component,computed,inject, input } from '@angular/core';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { ChannelMessage, ChannelSummary } from '../../../models/server';
import { MessageListComponent } from '../../message-list/message-list.component';
import { ChatInputComponent } from '../../chat-input/chat-input.component';
import { DmChannelSummary } from '../../../models/dm';
import { ChatViewComponent } from '../../chat-view/chat-view.component';
import { DmService } from '../../../services/dm.service';

@Component({
  imports: [TranslocoDirective, ChatViewComponent],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class ChatComponent {
  private dmService = inject(DmService);
  protected selectedDmChannel = this.dmService.selected;

  protected t = inject(TranslocoService);
  protected canWrite = computed(() => !this.selectedDmChannel()?.user.isDeleted);

  protected onSent(message: ChannelMessage): void {
    this.dmService.addMessage(message);
  }
}

