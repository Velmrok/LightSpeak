import { Component,computed,effect,inject, input } from '@angular/core';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { ChannelMessage, ChannelSummary } from '../../../models/server';
import { ChatViewComponent } from '../../chat-view/chat-view.component';
import { DmService } from '../../../services/dm.service';

@Component({
  imports: [TranslocoDirective, ChatViewComponent],
  selector: 'app-chat',
  styleUrl: './chat.component.scss',
  templateUrl: './chat.component.html',
})
export class DmChatComponent {
  private dmService = inject(DmService);
  public channelId = input.required<string>();
  protected selectedDmChannel = computed(() => this.dmService.getDmChannel(this.channelId()) ?? null);

  protected t = inject(TranslocoService);
  protected canWrite = computed(() => !this.selectedDmChannel()?.user.isDeleted);

  protected onSent(message: ChannelMessage): void {
    this.dmService.addMessage(message);
  }
   constructor() {
    effect(() => this.dmService.setLastChannel(this.channelId()));
  }

}

