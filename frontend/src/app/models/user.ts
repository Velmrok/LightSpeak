import { Permission } from "./server";

export type GlobalRole = 'admin';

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
