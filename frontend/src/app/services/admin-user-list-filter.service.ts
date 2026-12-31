import { Service } from '@angular/core';
import { AdminUserListItem, AdminUserSortBy, AdminUsersQuery,  PagedResponse } from '../models/admin.panel';

@Service()
export class AdminUserListFilterService {
    

    public getPaged(query: AdminUsersQuery, list: AdminUserListItem[]): PagedResponse<AdminUserListItem> {
       
        const page = query.page || 1;
        const pageSize = query.pageSize || 10;

        const filtered = this.filter(query,list);

        const sorted = this.sort(query,filtered);

        const total = sorted.length;
        const start = pageSize * (page - 1);
        const end = start + pageSize;
        const paged = sorted.slice(start, end);

        return {
            items: paged,
            page: page,
            pageSize: pageSize,
            total: total
        };
    }

    private filter(query: AdminUsersQuery, list: AdminUserListItem[]): AdminUserListItem[] {
        const search = query.search?.toLowerCase();
        const matchesSearch = (u: AdminUserListItem) :boolean  => !search || u.username.toLowerCase().includes(search);
        const matchesStatus = (u: AdminUserListItem) :boolean => !query.status || query.status === 'all' || query.status === (u.isDeleted ? 'deleted' : 'active');
        const matchesFrom = (u: AdminUserListItem) : boolean => !query.createdFrom || new Date(u.createdAt) >= new Date(query.createdFrom);
        const matchesTo = (u: AdminUserListItem) : boolean=> !query.createdTo || new Date(u.createdAt) <= new Date(query.createdTo);

        return list.filter((u) => matchesSearch(u) && matchesStatus(u) && matchesFrom(u) && matchesTo(u));
    }

    private sort(query: AdminUsersQuery, list: AdminUserListItem[]) : AdminUserListItem[]{
        const DATE_FIELDS: AdminUserSortBy[] = ['createdAt', 'deletedAt'];
        const dir = query.sortDir === 'desc' ? -1 : 1;
        const sortBy = query.sortBy || 'createdAt';
        
return list.sort((a, b) => {
            const x = a[sortBy];
            const y = b[sortBy];

            if (x === null && y === null) return 0;
            if (x === null) return 1;
            if (y === null) return -1;

            if (DATE_FIELDS.includes(sortBy)) {
                return dir * (new Date(x).getTime() - new Date(y).getTime());
            }
            const result = dir * x.localeCompare(y, 'pl');;

            return result !== 0 ? result : a.id.localeCompare(b.id);
        });
    }
}
