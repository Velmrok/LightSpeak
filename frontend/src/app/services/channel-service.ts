import {  inject, Service, signal } from '@angular/core';
import {  ChannelSummary } from '../models/server';
import { map, Observable, tap } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../models/api.response';
import { ServersService } from './servers-service';

@Service()
export class ChannelService {
    private http = inject(HttpClient);
    private serversService = inject(ServersService);

    private selectedChannels = signal<Map<string, string | null>>(new Map());


    public createChannel(name: string, serverId: string): Observable<ChannelSummary> {
        return this.http.post<ApiResponse<ChannelSummary>>(`/api/servers/${serverId}/channels`, { name }).pipe(
            map((res) => ({ id: res.data.id, name: res.data.name })),
            tap((channel) => this.serversService.addChannel(serverId, channel))
        );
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
    public lastChannel(serverId: string): string | null {
        return this.selectedChannels().get(serverId) ?? null;
    }
}
