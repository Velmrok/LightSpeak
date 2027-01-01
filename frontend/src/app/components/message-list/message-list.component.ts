import { DatePipe } from '@angular/common';
import {
  Component, DestroyRef, ElementRef, Injector, afterNextRender,
  computed, effect, inject, input, untracked, viewChild,
} from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { MessagesStoreService } from '../../services/messages-store.service';
import { ServersService } from '../../services/servers-service';
import { RolesService } from '../../services/roles.service';
import { ChannelMessage } from '../../models/server';

interface MessageGroup {
  id: string;
  sender: ChannelMessage['sender'];
  timestamp: string;
  messages: ChannelMessage[];
}



const LOAD_THRESHOLD_PX = 200; 
const STICK_THRESHOLD_PX = 50; 

@Component({
  selector: 'app-message-list',
  imports: [DatePipe, TranslocoDirective],
  templateUrl: './message-list.component.html',
  styleUrl: './message-list.component.scss',
})
export class MessageListComponent {
  private readonly store = inject(MessagesStoreService);
  protected readonly serversService = inject(ServersService);
  private readonly injector = inject(Injector);
  private readonly destroyRef = inject(DestroyRef);
  public readonly channelId = input.required<string>();
  protected readonly serverId = computed(() => this.serversService.getServerIdForChannel(this.channelId()) ?? '');
  protected readonly state = this.store.select(this.channelId);
  private readonly newestMessageId = computed(() => this.state().messages.at(-1)?.id);

  protected readonly roleService = inject(RolesService);

  private readonly panel = viewChild.required<ElementRef<HTMLElement>>('panel');

  private readyToScroll = false;
  private stickToBottom = true;

  protected readonly groups = computed(() => {
    const result: MessageGroup[] = [];
    for (const message of this.state().messages) {
      const last = result.at(-1);
      if (last && !this.shouldCountAsNewMessage(last.messages.at(-1)!, message)) {
        last.messages.push(message);
      } else {
        result.push({ id: message.id, sender: message.sender, timestamp: message.timestamp, messages: [message] });
      }
    }
    
return result;
  });

  public constructor() {

    effect(() => {
      const id = this.channelId();
      this.store.statesCacheVersion();
      untracked(() => void this.enterChannel(id));
    });

    effect(() => {
      this.newestMessageId();
      untracked(() => {
        if (this.readyToScroll && this.stickToBottom) {
          this.afterRender(() => this.scrollToBottom());
        }
      });
    });

   
    afterNextRender(() => {
      const observer = new ResizeObserver(() => {
        if (this.readyToScroll && this.stickToBottom) this.scrollToBottom();
      });
      observer.observe(this.panel().nativeElement);
      this.destroyRef.onDestroy(() => observer.disconnect());
    });
  }
  protected shouldCountAsNewMessage(prevmessage: ChannelMessage, message: ChannelMessage): boolean {
    if (prevmessage.sender.id !== message.sender.id) return true;
    const prevTime = new Date(prevmessage.timestamp).getTime();
    const currTime = new Date(message.timestamp).getTime();
    
return (currTime - prevTime) > 5 * 60 * 1000;
  }

  protected onScroll(): void {
    if (!this.readyToScroll) return;
    const el = this.panel().nativeElement;
    const distance = distanceFromBottom(el);

    this.store.rememberScroll(this.channelId(), distance);
    this.stickToBottom = distance < STICK_THRESHOLD_PX;

    this.loadMessagesIfNearTop();
  }

  protected retry(): void {
    void this.loadOlderKeepingPosition();
  }

  private async enterChannel(id: string): Promise<void> {
    this.readyToScroll = false;
    if (!this.store.snapshot(id).initialized) {
      await this.store.loadOlder(id);
      if (this.destroyRef.destroyed) return;
      if (id !== this.channelId()) return;
    }
    this.afterRender(() => {
      this.restoreScroll(id);
      this.readyToScroll = true;
      this.loadMessagesIfNearTop();
    });
  }

  private async loadOlderKeepingPosition(): Promise<void> {
    const id = this.channelId();
    const el = this.panel().nativeElement;
    const heightBefore = el.scrollHeight;

    const added = await this.store.loadOlder(id);
    if (!added || id !== this.channelId() || this.destroyRef.destroyed) return;

    this.afterRender(() => {
      el.scrollTop += el.scrollHeight - heightBefore;
      this.loadMessagesIfNearTop();
    });
  }
  private loadMessagesIfNearTop(): void {
    const el = this.panel().nativeElement;
    const { hasMore, error } = this.store.snapshot(this.channelId());
    if (hasMore && !error && el.scrollTop < LOAD_THRESHOLD_PX) {
      void this.loadOlderKeepingPosition();
    }
  }

  private restoreScroll(id: string): void {
    const el = this.panel().nativeElement;
    const saved = this.store.savedScroll(id);
    el.scrollTop = el.scrollHeight - el.clientHeight - saved;
    this.stickToBottom = saved < STICK_THRESHOLD_PX;
  }

  private scrollToBottom(): void {
    const el = this.panel().nativeElement;
    el.scrollTop = el.scrollHeight;
  }

  private afterRender(callback: () => void): void {
    afterNextRender(callback, { injector: this.injector });
  }
}

function distanceFromBottom(el: HTMLElement): number {
  return el.scrollHeight - el.clientHeight - el.scrollTop;
}