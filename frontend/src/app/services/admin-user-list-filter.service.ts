import { Service } from '@angular/core';
import { AdminUserListItem, AdminUserSortBy, AdminUsersQuery, AdminUserStatus, PagedResponse } from '../models/admin.panel';

@Service()
export class AdminUserListFilterService {

    public Filter(query:AdminUsersQuery, list:AdminUserListItem[]):PagedResponse<AdminUserListItem>{
        const expectedStatus = (user:AdminUserListItem) :AdminUserStatus => user.isDeleted ? 'deleted' : 'active';
        const d = (date:string) : Date => new Date(date);
        const dir = query.sortDir === 'desc' ? -1 : 1;
        const sortBy = query.sortBy || 'createdAt';
        const DATE_FIELDS: AdminUserSortBy[] = ['createdAt', 'deletedAt'];
        const page = query.page || 1;
        const pageSize = query.pageSize || 10;

        const filtered = list.filter((user)=>
            (!query.search || user.username.toLowerCase().includes(query.search.toLowerCase())) &&
            (!query.status || query.status==='all' || query.status === expectedStatus(user)) &&
            (!query.createdFrom || d(user.createdAt) >= d(query.createdFrom)) &&
            (!query.createdTo || d(user.createdAt) <= d(query.createdTo))

        );

        const sorted = filtered.sort((a, b) => {
            const x = a[sortBy];
            const y = b[sortBy];

            if (x === null && y === null) return 0;
            if (x === null) return 1;
            if (y === null) return -1;

            if (DATE_FIELDS.includes(sortBy)) {
                return dir * (d(x).getTime() - d(y).getTime());
            }
            const result = dir * x.localeCompare(y, 'pl');;
            return result !== 0 ? result : a.id.localeCompare(b.id);
        });

        const total = sorted.length;
        const start = pageSize * (page-1);
        const end = start + pageSize;
        const paged = sorted.slice(start,end);

        return {
            items: paged,
            page: page,
            pageSize: pageSize, 
            total: total
        }
    }
}
