import { computed, inject, Service, signal } from '@angular/core';
import { ChannelMessage, ChannelSummary } from '../models/server';
import { map, Observable, tap } from 'rxjs';
import { HttpClient, HttpParams } from '@angular/common/http';
import { ApiResponse } from '../models/api.response';
import { ServersService } from './servers-service';

@Service()
export class ChannelService {
    private http = inject(HttpClient);
    private serversService = inject(ServersService);
    private channelsSummary = signal<Map<string, ChannelSummary[]>>(new Map());
    private selectedChannels = signal<Map<string, string | null>>(new Map());

   
    public createChannel(name: string, serverId: string): Observable<ChannelSummary> {
        return this.http.post<ApiResponse<ChannelSummary>>('/api/channels', { name }).pipe(
            map((res) => res.data),
            tap((channel) => {
                this.channelsSummary.update((m) => {
                    return new Map(m).set(serverId, [...(m.get(serverId) || []), channel]);
                });
            })
        );
    }

    public getChannelSummary(serverId: string, channelId: string): ChannelSummary | null {
        return this.channelsSummary().get(serverId)?.find((c) => c.id === channelId) || null;
    }
    public getSelectedChannel(serverId: string): string | null {
        return this.selectedChannels().get(serverId)
            ?? this.serversService.getServerDetails(serverId)?.channels[0]?.id
            ?? null;
    }
  
    public selectChannel(channelId: string): void {
        const serverId = this.serversService.getServerIdForChannel(channelId);
        if (!serverId) return;
        this.selectedChannels.update((m) => new Map(m).set(serverId, channelId));
    }
}
