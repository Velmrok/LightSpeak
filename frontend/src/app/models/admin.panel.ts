export type AdminUserStatus = 'active' | 'deleted' | 'all';

export type AdminUserSortBy = 'createdAt' | 'username' | 'email' | 'deletedAt';

export type SortDir = 'asc' | 'desc';

export interface AdminUsersQuery {
    search?: string;
    status?: AdminUserStatus;
    createdFrom?: string;
    createdTo?: string;
    sortBy?: AdminUserSortBy;
    sortDir?: SortDir;
    page?: number;
    pageSize?: number;
}

export interface AdminUserListItem {
    id: string;
    username: string;
    email: string;
    avatarUrl: string;
    createdAt: string;
    isDeleted: boolean;
    deletedAt: string | null;
}

export interface AdminUserDetails {
    id: string;
    username: string;
    email: string;
    avatarUrl: string;
    language: string;
    createdAt: string;
    isDeleted: boolean;
    deletedAt: string | null;
    roles: string[];
}

export interface CreateUserRequest {
    username: string;
    email: string;
    password: string;
    roles?: string[] | null;
}

export interface UpdateUserRequest {
    username?: string | null;
    email?: string | null;
    password?: string | null;
    roles?: string[] | null;
}

export interface CreateUserResponse {
    id: string;
}

export interface PagedResponse<T> {
    items: T[];
    page: number;
    pageSize: number;
    total: number;
}
