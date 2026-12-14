import { computed, Service, signal } from '@angular/core';
import { Section } from '../models/section';
import { DmChannelSummary } from '../models/dm';
import { ChannelMessage } from '../models/server';

@Service()
export class DmService {
    private status = signal<'ok' | 'error'>('ok');
    private dmChannels = signal<DmChannelSummary[]>([]);
    private selectedId = signal<string | null>(null);


    public readonly selected = computed(() =>
        this.dmChannels().find((c) => c.id === this.selectedId()) ?? null);

    public setSection(section: Section<DmChannelSummary[]>): void {
        if (section.status === 'ok') {
            this.dmChannels.set(section.data);
            this.status.set('ok');
        } else {
            this.dmChannels.set([]);
            this.status.set('error');
        }

    }
    public select(channelId: string): void {
        this.selectedId.set(channelId);
    }
    public getDmChannels(): DmChannelSummary[] {
        return this.dmChannels();
    }
    public getStatus(): 'ok' | 'error' {
        return this.status();
    }
    public addMessage(message: ChannelMessage): void {
        this.dmChannels.update((list) => {
            const dm = list.find((c) => c.id === message.channelId);
            if (!dm) return list;
            const updated: DmChannelSummary = {
                ...dm,
                lastMessage: { senderId: message.sender.id, content: message.content, timestamp: message.timestamp },
            };
            return [updated, ...list.filter((c) => c.id !== message.channelId)];
        });
    }
}
