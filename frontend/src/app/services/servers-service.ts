import { computed, inject, Service, signal } from '@angular/core';
import { ChannelSummary, Invite, Role, ServerDetails, ServerSummary } from '../models/server';
import { CreateServerRequest, CreateServerResponse } from '../models/api/create.server';
import { tap } from 'rxjs/internal/operators/tap';
import { HttpClient } from '@angular/common/http';
import { ApiResponse } from '../models/api.response';
import { map, Observable, of, switchMap } from 'rxjs';
import { Section } from '../models/section';
import { Member } from '../models/user';
import { NO_PERMISSIONS, PermissionSet } from './permission-set';

@Service()
export class ServersService {
    private http = inject(HttpClient);
    private status = signal<'ok' | 'error'>('ok');
    private serversSummary = signal<ServerSummary[]>([]);
    private serversDetails = signal<ReadonlyMap<string, ServerDetails>>(new Map());


    private readonly membersByServer = computed(() => {
        const result = new Map<string, Map<string, Member>>();
        for (const [serverId, details] of this.serversDetails()) {
            result.set(serverId, new Map(details.members.map((m) => [m.id, m])));
        }
        
return result;
    });
    private readonly serverIdByChannelId = computed(() => {
        const byId = new Map<string, string>();
        for (const [serverId, details] of this.serversDetails()) {
            for (const channel of details.channels) byId.set(channel.id, serverId);
        }

        return byId;
    });

    public add(server: ServerSummary): void {
        this.serversSummary.update((list) => [server, ...list]);
    }
    public create(request: CreateServerRequest): Observable<ApiResponse<CreateServerResponse>> {
        return this.http.post<ApiResponse<CreateServerResponse>>('/api/servers', request).pipe(
            tap((res) => this.add({ id: res.data.serverId, name: request.name, avatarUrl: '' }))
        );
    }
    public join(code: string): Observable<string> {
        return this.http
            .post<ApiResponse<{ serverId: string }>>('/api/servers/join', {}, { params: { code } })
            .pipe(
                map((res) => res.data.serverId),
                switchMap((id) => this.refreshServerDetails(id).pipe(
                    tap((d) => this.add({ id: d.id, name: d.name, avatarUrl: d.avatarUrl })),
                    map(() => id),
                )),
            );
    }
    public createInvite(serverId: string, lifetimeMinutes: number): Observable<Invite> {
        return this.http
            .post<ApiResponse<Invite>>(`/api/servers/${serverId}/invites`, { lifetimeMinutes })
            .pipe(map((res) => res.data));
    }
    public getServerSummary(serverId: string): ServerSummary | null {
        return this.serversSummary().find((s) => s.id === serverId) ?? null;
    }
    public getServersSummaryList(): ServerSummary[] {
        return this.serversSummary();
    }
    public getServerDetails(serverId: string): ServerDetails | null {
        return this.serversDetails().get(serverId) ?? null;
    }
    public getServerIdForChannel(channelId: string): string | null {
        return this.serverIdByChannelId().get(channelId) ?? null;
    }
    public loadServerDetails(serverId: string): Observable<ServerDetails> {
        const cached = this.serversDetails().get(serverId);
        if (cached) {
            return of(cached);
        }
        
return this.refreshServerDetails(serverId);
    }
    public refreshServerDetails(serverId: string): Observable<ServerDetails> {
        return this.http
            .get<ApiResponse<ServerDetails>>(`/api/servers/${serverId}`)
            .pipe(
                map((res) => ({ ...res.data, members: res.data.members.map((m) => ({ ...m, avatarUrl: m.avatarUrl || '/images/default-avatar.svg' })) })),
                tap((details) =>
                    this.serversDetails.update((m) => new Map(m).set(serverId, details))
                )
            );
    }
    public permissionsFor(serverId: string): PermissionSet {
        const details = this.serversDetails().get(serverId);
        
return details ? new PermissionSet(details.myPermissions) : NO_PERMISSIONS;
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

    public getMember(userId: string, serverId: string): Member | null {
        return this.membersByServer().get(serverId)?.get(userId) ?? null;
    }
    public addChannel(serverId: string, channel: ChannelSummary): void {
        this.serversDetails.update((m) => {
            const details = m.get(serverId);
            if (!details) return m;
            
return new Map(m).set(serverId, { ...details, channels: [...details.channels, channel] });
        });
    }
    public setMemberRoles(serverId: string, userId: string, change: (ids: string[]) => string[]): void {
        this.serversDetails.update((m) => {
            const details = m.get(serverId);
            if (!details) return m;
            const members = details.members.map((mb) => (mb.id === userId ? { ...mb, roleIds: change(mb.roleIds) } : mb));
            
return new Map(m).set(serverId, { ...details, members });
        });
    }
    public removeMember(serverId: string, userId: string): void {
        this.serversDetails.update((m) => {
            const details = m.get(serverId);
            if (!details) return m;

            return new Map(m).set(serverId, { ...details, members: details.members.filter((mb) => mb.id !== userId) });
        });
    }
    public setRoles(serverId: string, roles: Role[]): void {
        this.serversDetails.update((m) => {
            const details = m.get(serverId);
            if (!details) return m;
            
return new Map(m).set(serverId, { ...details, roles });
        });
    }


}