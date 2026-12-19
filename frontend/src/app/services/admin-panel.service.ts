import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { forkJoin, map, Observable, of, tap } from 'rxjs';
import { ApiResponse } from '../models/api.response';
import { AdminUserDetails, AdminUserListItem, AdminUserProfile, AdminUserStats, AdminUsersQuery, CreateUserRequest, PagedResponse, UpdateUserRequest } from '../models/admin.panel';

@Service()
export class AdminPanelService {
    private http = inject(HttpClient);
    private userDetailsCache = new Map<string, AdminUserDetails>();

    public getUsers(query: AdminUsersQuery): Observable<PagedResponse<AdminUserListItem>> {
        let params = new HttpParams();
        for (const [key, value] of Object.entries(query)) {
            if (value !== undefined && value !== null && value !== '') {
                params = params.set(key, String(value));
            }
        }

        return this.http
            .get<ApiResponse<PagedResponse<AdminUserListItem>>>('/api/admin/users', { params })
            .pipe(
                map((res) => ({
                    ...res.data,
                    items: res.data.items.map((u) => ({ ...u, avatarUrl: u.avatarUrl || '/images/default-avatar.svg' })),
                }))
            );
    }

    public getUserDetails(userId: string): Observable<AdminUserDetails> {
        if (this.userDetailsCache.has(userId)) {
            return of(this.userDetailsCache.get(userId)!);
        }
        return forkJoin({
            profile: this.http.get<ApiResponse<AdminUserProfile>>(`/api/admin/users/${userId}`),
            stats: this.http.get<ApiResponse<AdminUserStats>>(`/api/servers/admin/users/${userId}/stats`),
        }).pipe(
            map(({ profile, stats }) => ({
                ...profile.data,
                avatarUrl: profile.data.avatarUrl || '/images/default-avatar.svg',
                stats: stats.data,
            })),
            tap((details) => this.userDetailsCache.set(userId, details))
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
