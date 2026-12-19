import { Permission } from "./server";

export const GLOBAL_ROLES = ['admin'] as const;

export type GlobalRole = (typeof GLOBAL_ROLES)[number];

export interface User{
    id: string;
    username: string;
    avatarUrl: string;
    language: 'en' | 'pl';
    roles: GlobalRole[];
}
export interface Member{
    id: string;
    username: string;
    avatarUrl: string;
    isDeleted: boolean;
    roleIds: string[];
}
