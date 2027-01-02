import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { map, Observable, tap } from 'rxjs';
import { ApiResponse } from '../models/api.response';
import { Ban, EVERYONE_ROLE_NAME, OWNER_ROLE_NAME, Role } from '../models/server';
import { Member } from '../models/user';
import { AuthService } from './auth-service';
import { RolesService } from './roles.service';
import { ServersService } from './servers-service';

@Service()
export class MembersService {
  private http = inject(HttpClient);
  private serversService = inject(ServersService);
  private rolesService = inject(RolesService);
  private authService = inject(AuthService);

  public getMembers(serverId: string): Member[] {
    return this.serversService.getServerDetails(serverId)?.members ?? [];
  }

  public isMe(member: Member): boolean {
    return this.authService.getUser()?.id === member.id;
  }

  public canBeManagedByMe(serverId: string, member: Member): boolean {
    if (this.isMe(member)) return true;

    return this.myTopPriority(serverId) < this.topPriority(serverId, member);
  }

  public canBeModeratedByMe(serverId: string, member: Member): boolean {
    return !this.isMe(member) && !this.isOwner(serverId, member) && this.canBeManagedByMe(serverId, member);
  }

  public getRolesAssignableByMe(serverId: string): Role[] {
    const myTop = this.myTopPriority(serverId);

    return this.rolesService
      .getRoles(serverId)
      .filter((r) => r.priority > myTop && r.name !== OWNER_ROLE_NAME && r.name !== EVERYONE_ROLE_NAME)
      .sort((a, b) => a.priority - b.priority);
  }

  public kick(serverId: string, userId: string): Observable<void> {
    return this.http
      .delete<void>(`/api/servers/${serverId}/members/${userId}`)
      .pipe(tap(() => this.serversService.removeMember(serverId, userId)));
  }

  public ban(serverId: string, userId: string): Observable<void> {
    return this.http
      .post<void>(`/api/servers/${serverId}/bans/${userId}`, {})
      .pipe(tap(() => this.serversService.removeMember(serverId, userId)));
  }

  public getBans(serverId: string): Observable<Ban[]> {
    return this.http
      .get<ApiResponse<{ bans: Ban[] }>>(`/api/servers/${serverId}/bans`)
      .pipe(map((res) => res.data.bans.map((b) => ({ ...b, avatarUrl: b.avatarUrl || '/images/default-avatar.svg' }))));
  }

  public unban(serverId: string, userId: string): Observable<void> {
    return this.http.delete<void>(`/api/servers/${serverId}/bans/${userId}`);
  }

  private isOwner(serverId: string, member: Member): boolean {
    return this.rolesService.getMemberRoles(serverId, member).some((r) => r.name === OWNER_ROLE_NAME);
  }

  private topPriority(serverId: string, member: Member): number {
    return this.rolesService.getMemberRoles(serverId, member)[0]?.priority ?? Number.MAX_SAFE_INTEGER;
  }

  private myTopPriority(serverId: string): number {
    const userId = this.authService.getUser()?.id;
    const me = userId ? this.serversService.getMember(userId, serverId) : null;

    return me ? this.topPriority(serverId, me) : Number.MAX_SAFE_INTEGER;
  }
}
