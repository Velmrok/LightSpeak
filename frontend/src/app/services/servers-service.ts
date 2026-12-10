import { computed, inject, Service, signal } from '@angular/core';
import { ServerDetails, ServerSummary } from '../models/server';
import { CreateServerRequest, CreateServerResponse } from '../models/api/create.server';
import { tap } from 'rxjs/internal/operators/tap';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../models/api.response';
import { map, Observable, of } from 'rxjs';
import { ChannelService } from './channel-service';
import { Section } from '../models/section';
import { Member } from '../models/user';

@Service()
export class ServersService {
    private http = inject(HttpClient);
    private channelService = inject(ChannelService);
    private status = signal<'ok' | 'error'>('ok');
    public serversSummary = signal<ServerSummary[]>([]);
    public serversDetails = signal<Map<string, ServerDetails>>(new Map());

    private selectedChannels = signal<Map<string, string | null>>(new Map());
    private readonly membersById = computed(() => {
        const byId = new Map<string, Member>();
        for (const details of this.serversDetails().values()) {
            for (const member of details.members) byId.set(member.id, member);
        }
        return byId;
    });

    public add(server: ServerSummary): void {
        this.serversSummary.update((list) => [server,...list]);
    }
    public create(request: CreateServerRequest) : Observable<ApiResponse<CreateServerResponse>>{
        return this.http.post<ApiResponse<CreateServerResponse>>('/api/servers', request).pipe(
            tap((res) => this.add({ id: res.data.serverId, name: request.name, avatarUrl: '' }))
        );
    }
    public getServerDetails(serverId: string): Observable<ServerDetails>{
        const cached = this.serversDetails().get(serverId);
        if (cached) {
            return of(cached);
        }

        return this.http
            .get<ApiResponse<ServerDetails>>(`/api/servers/${serverId}`)
            .pipe(
                map((res) => ({...res.data, members: res.data.members.map((m) => ({...m, avatarUrl: m.avatarUrl || '/images/default-avatar.svg'}))})),
                tap((details) =>
                    this.serversDetails.update((m) => new Map(m).set(serverId, details))
                )
            );
    }
    public setSection(section: Section<ServerSummary[]>): void {
        if (section.status === 'ok') {
            this.serversSummary.set(section.data);
            this.status.set('ok');
        } else {
            this.serversSummary.set([]);
            this.status.set('error');
        }

    }
    public getStatus(): 'ok' | 'error' {
        return this.status();
    }
    public getSelectedChannel(serverId: string): string | null {
        return this.selectedChannels().get(serverId)
            ?? this.serversDetails().get(serverId)?.channels[0]?.id
            ?? null;
    }
    public selectChannel(serverId: string, channelId: string): void {
        this.selectedChannels.update((m) => new Map(m).set(serverId, channelId));
    }
    public getMember(userId: string): Member | null {
    return this.membersById().get(userId) ?? null;
}
}