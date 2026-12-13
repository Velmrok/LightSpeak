import { Permission } from "./server";

export interface User{
    id: string;
    username: string;
    avatarUrl: string;
    language: 'en' | 'pl';
}
export interface Member{
    id: string;
    username: string;
    avatarUrl: string;
    isDeleted: boolean;
    roleIds: string[];
}
