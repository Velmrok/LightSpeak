import { Component, computed, inject, input } from '@angular/core';
import { MessagesStoreService } from '../../services/messages-store.service';

@Component({
  imports: [],
  selector: 'app-chat-input',
  styleUrl: './chat-input.component.scss',
  templateUrl: './chat-input.component.html',
})
export class ChatInputComponent {
  private store = inject(MessagesStoreService);
  public channelId = input.required<string>();
  public placeholder = input.required<string>();

  protected text = computed(() => this.store.draft(this.channelId()));

  protected onInput(el: HTMLTextAreaElement): void {
    this.store.setDraft(this.channelId(), el.value);
    el.style.height = 'auto';
    el.style.height = el.scrollHeight + 'px';
  }

  protected async submit(): Promise<void> {
    const channelId = this.channelId();
    const content = this.text().trim();
    if (!content) return;

    this.store.setDraft(channelId, '');
    try {
      await this.store.send(channelId, content);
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