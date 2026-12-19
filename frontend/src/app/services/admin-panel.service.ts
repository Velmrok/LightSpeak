import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ApiResponse } from '../models/api.response';
import { AdminUserListItem, AdminUsersQuery, PagedResponse } from '../models/admin.panel';

@Service()
export class AdminPanelService {
    private http = inject(HttpClient);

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
}
