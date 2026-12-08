import { inject, Service, signal } from '@angular/core';
import { ChannelMessage, ChannelSummary } from '../models/server';
import { map, Observable, tap } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../models/api.response';

@Service()
export class ChannelService {
    private http = inject(HttpClient);
    private channelsSummary= signal<Map<string, ChannelSummary[]>>(new Map());
    
    public createChannel(name: string, serverId: string) : Observable<ChannelSummary>{
        return this.http.post<ApiResponse<ChannelSummary>>('/api/channels', { name }).pipe(
            map((res) => res.data),
            tap((channel) => {
                this.channelsSummary.update((m) => {
                    return new Map(m).set(serverId, [...(m.get(serverId) || []), channel]);
                });
            })
        );
    }

    public getMessages(channelId: string): Observable<ChannelMessage[]> {
        return this.http
            .get<ApiResponse<{ messages: ChannelMessage[] }>>(`/api/servers/channels/${channelId}/messages`)
            .pipe(map((res) => res.data.messages));
    }
    public getChannelSummary(serverId: string, channelId: string): ChannelSummary | null {
        return this.channelsSummary().get(serverId)?.find((c) => c.id === channelId) || null;
    }
}
