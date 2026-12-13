import { HttpClient } from "@angular/common/http";
import { inject, Service, signal } from "@angular/core";
import { ServersService } from "./servers-service";
import { Permission, Role } from "../models/server";
import { Observable } from "rxjs/internal/Observable";
import { ApiResponse } from "../models/api.response";
import { map } from "rxjs/internal/operators/map";
import { tap } from "rxjs/internal/operators/tap";
import { switchMap } from "rxjs";

@Service()
export class RolesService {
  private http = inject(HttpClient);
  private serversService = inject(ServersService);
  private rolesByServer = signal<ReadonlyMap<string, Role[]>>(new Map());

  public getRoles(serverId: string): Role[] {
    return this.rolesByServer().get(serverId) ?? [];
  }

  public loadRoles(serverId: string): Observable<Role[]> {
    return this.http.get<ApiResponse<{ roles: Role[] }>>(`/api/servers/${serverId}/roles`).pipe(
      map((res) => res.data.roles),
      tap((roles) => this.rolesByServer.update((m) => new Map(m).set(serverId, roles))),
    );
  }

  public createRole(serverId: string, name: string, priority: number, permissions: Permission[]): Observable<unknown> {
    return this.http.post(`/api/servers/${serverId}/roles`, { name, priority, permissions }).pipe(
      switchMap(() => this.loadRoles(serverId)),
    );
  }

  public assignRole(serverId: string, userId: string, roleId: string): Observable<unknown> {
    return this.http.put(`/api/servers/${serverId}/members/${userId}/roles/${roleId}`, {}).pipe(
      tap(() => this.serversService.setMemberRoles(serverId, userId, (ids) => [...ids, roleId])),
    );
  }

  public removeRole(serverId: string, userId: string, roleId: string): Observable<unknown> {
    return this.http.delete(`/api/servers/${serverId}/members/${userId}/roles/${roleId}`).pipe(
      tap(() => this.serversService.setMemberRoles(serverId, userId, (ids) => ids.filter((id) => id !== roleId))),
    );
  }
}