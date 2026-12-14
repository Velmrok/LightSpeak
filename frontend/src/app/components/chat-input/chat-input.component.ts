import { afterRenderEffect, Component, computed, ElementRef, inject, input, output, viewChild } from '@angular/core';
import { MessagesStoreService } from '../../services/messages-store.service';
import { ChannelMessage } from '../../models/server';

@Component({
  imports: [],
  selector: 'app-chat-input',
  styleUrl: './chat-input.component.scss',
  templateUrl: './chat-input.component.html',
})
export class ChatInputComponent {
  private store = inject(MessagesStoreService);
  public disabled = input.required<boolean>();
  public channelId = input.required<string>();
  public placeholder = input.required<string>();
  public sent = output<ChannelMessage>();
  private textArea = viewChild.required<ElementRef<HTMLTextAreaElement>>('textArea');

  protected text = computed(() => this.store.draft(this.channelId()));

  public constructor() {
    afterRenderEffect(() => {
      this.text();
      const el = this.textArea().nativeElement;
      el.style.height = 'auto';
      el.style.height = el.scrollHeight + 'px';
    });
  }

  protected onInput(el: HTMLTextAreaElement): void {
    this.store.setDraft(this.channelId(), el.value);
  }

  protected async submit(): Promise<void> {
    const channelId = this.channelId();
    const content = this.text().trim();
    if (!content) return;

    this.store.setDraft(channelId, '');
    try {
      const message = await this.store.send(channelId, content);
      this.sent.emit(message);
    } catch {
      this.store.setDraft(channelId, content);
    }
  }

  protected onKeydown(e: KeyboardEvent): void {
    if (e.key === 'Enter' && !e.shiftKey) {
      e.preventDefault();
      this.submit();
    }
  }

}