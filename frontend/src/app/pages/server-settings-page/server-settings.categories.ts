import { CategorySettings } from "../../models/settings";

export const ROLES_CATEGORY: CategorySettings = {
    nameKey: 'settings.server.roles',
    icon: 'shield',
    route: 'roles',
    permission: undefined,
};
export const MEMBERS_CATEGORY: CategorySettings = {
    nameKey: 'settings.server.members',
    icon: 'Groups',
    route: 'members',
    permission: undefined,
};
export const BANS_CATEGORY: CategorySettings = {
    nameKey: 'settings.server.bans',
    icon: 'block',
    route: 'bans',
    permission: undefined,
};
export const CATEGORIES: CategorySettings[] = [
    ROLES_CATEGORY,
    MEMBERS_CATEGORY,
    BANS_CATEGORY,
];