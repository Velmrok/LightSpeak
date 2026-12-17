import { HttpClient } from "@angular/common/http";
import { inject, Service, signal } from "@angular/core";
import { ServersService } from "./servers-service";
import { PatchRoleRequest, Permission, Role, SenderSnapshot} from "../models/server";
import { Observable } from "rxjs/internal/Observable";
import { map } from "rxjs/internal/operators/map";
import { tap } from "rxjs/internal/operators/tap";
import { catchError, of, switchMap, throwError } from "rxjs";
import { Member } from "../models/user";

@Service()
export class RolesService {
    private http = inject(HttpClient);
    private serversService = inject(ServersService);

    public getRoles(serverId: string): Role[] {
        return this.serversService.getServerDetails(serverId)?.roles ?? [];
    }

    public createRole(serverId: string, name: string, priority: number, color: string, permissions: Permission[]): Observable<void> {
        return this.http.post<void>(`/api/servers/${serverId}/roles`, { name, priority, color, permissions }).pipe(
            switchMap(() => this.serversService.refreshServerDetails(serverId)),
            map(() => undefined),
        );
    }

    public patchRole(serverId: string, roleId: string, changes: PatchRoleRequest): Observable<void> {
        return this.http.patch<void>(`/api/servers/${serverId}/roles`, { roleId, ...changes }).pipe(
            switchMap(() => this.serversService.refreshServerDetails(serverId)),
            map(() => undefined),
        );
    }

    public deleteRole(serverId: string, roleId: string): Observable<void> {
        return this.http.delete<void>(`/api/servers/${serverId}/roles/${roleId}`).pipe(
            switchMap(() => this.serversService.refreshServerDetails(serverId)),
            map(() => undefined),
        );
    }

    public assignRole(serverId: string, userId: string, roleId: string): Observable<void> {
        return this.http.put<void>(`/api/servers/${serverId}/members/${userId}/roles/${roleId}`, {}).pipe(
            tap(() => this.serversService.setMemberRoles(serverId, userId, (ids) => [...ids, roleId])),
        );
    }

    public removeRole(serverId: string, userId: string, roleId: string): Observable<void> {
        return this.http.delete<void>(`/api/servers/${serverId}/members/${userId}/roles/${roleId}`).pipe(
            tap(() => this.serversService.setMemberRoles(serverId, userId, (ids) => ids.filter((id) => id !== roleId))),
        );
    }

    public getMemberColor(serverId: string, senderid: string): string | null {
        const member = this.serversService.getMember(senderid, serverId);
        if (!member) return null;
        return this.getMemberRoles(serverId, member)[0]?.color ?? null;
    }
    public getMemberRoles(serverId: string, member: Member): Role[] {
        const ids = member.roleIds ?? [];
        return this.getRoles(serverId)
            .filter((r) => ids.includes(r.id))
            .sort((a, b) => a.priority - b.priority);
    }
    public getRolesToMembers(serverId: string): Map<Role, Member[]> {
        const roles = this.getRoles(serverId);
        const members = this.serversService.getServerDetails(serverId)?.members ?? [];
        const map = new Map<Role, Member[]>();
        for (const role of roles) {
            map.set(role, []);
        }
        for (const member of members) {
            const top = this.getMemberRoles(serverId, member)[0];
            if (top) map.get(top)?.push(member);
        }
        return map;
    }
    public reorderRoles(serverId: string, roleIds: string[]): Observable<void> {
        const previous = this.getRoles(serverId);
        const byId = new Map(previous.map((r) => [r.id, r]));
        const reordered = roleIds.map((id, index) => ({ ...byId.get(id)!, priority: index }));

        this.serversService.setRoles(serverId, reordered);

        return this.http.put<void>(`/api/servers/${serverId}/roles/order`, { roleIds }).pipe(
            catchError((err) => {
                this.serversService.setRoles(serverId, previous);
                return throwError(() => err);
            }),
        );
    }

}