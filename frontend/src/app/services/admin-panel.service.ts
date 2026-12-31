import { HttpClient } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { forkJoin, map, Observable,  tap } from 'rxjs';
import { ApiResponse } from '../models/api.response';
import { AdminUserDetails, AdminUserListItem, AdminUserProfile, AdminUserStats, AdminUsersQuery, CreateUserRequest, PagedResponse, UpdateUserRequest } from '../models/admin.panel';
import { AdminUserListFilterService } from './admin-user-list-filter.service';

@Service()
export class AdminPanelService {
    private http = inject(HttpClient);
    private adminUserListFilterService = inject(AdminUserListFilterService);
    private users = signal<AdminUserListItem[]>([]);

    public fetchUsers(): Observable<void> {
        return this.http
            .get<ApiResponse<AdminUserListItem[]>>('/api/admin/users/all')
            .pipe(
                map((res) => res.data.map((u) => ({ ...u, avatarUrl: u.avatarUrl || '/images/default-avatar.svg' }))),
                tap((u) => this.users.set(u)),
                map(()=>undefined)
            );
    }
    public getUsers(query: AdminUsersQuery) : PagedResponse<AdminUserListItem>{
        return this.adminUserListFilterService.getPaged(query,this.users());
    }


    public getUserDetails(userId: string): Observable<AdminUserDetails> {
        return forkJoin({
            profile: this.http.get<ApiResponse<AdminUserProfile>>(`/api/admin/users/${userId}`),
            stats: this.http.get<ApiResponse<AdminUserStats>>(`/api/servers/admin/users/${userId}/stats`),
        }).pipe(
            map(({ profile, stats }) => ({
                ...profile.data,
                avatarUrl: profile.data.avatarUrl || '/images/default-avatar.svg',
                stats: stats.data,
            }))
        );
    }
    public createUser(request: CreateUserRequest): Observable<string> {
        return this.http.post<ApiResponse<{ id: string }>>('/api/admin/users', request).pipe(map((res) => res.data.id));
    }
    public updateUser(userId: string, request: UpdateUserRequest): Observable<void> {
        return this.http.patch<void>(`/api/admin/users/${userId}`, request);
    }

    public deleteUser(userId: string): Observable<void> {
        return this.http.delete<void>(`/api/admin/users/${userId}`);
    }
}
