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

export interface AdminUserProfile {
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

export interface AdminUserServerItem {
    id: string;
    name: string;
    avatarUrl: string;
    memberCount: number;
    isOwner: boolean;
    roles: string[];
    messageCount: number;
}

export interface AdminUserStats {
    serverCount: number;
    ownedServerCount: number;
    dmChannelCount: number;
    messageCount: number;
    serverMessageCount: number;
    dmMessageCount: number;
    firstMessageAt: string | null;
    lastMessageAt: string | null;
    servers: AdminUserServerItem[];
}

export interface AdminUserDetails extends AdminUserProfile {
    stats: AdminUserStats;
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
