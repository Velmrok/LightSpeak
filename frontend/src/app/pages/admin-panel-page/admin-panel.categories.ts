import { CategorySettings } from "../../models/settings";

export const USERS_CATEGORY: CategorySettings = {
    nameKey: 'settings.admin.users',
    icon: 'group',
    route: 'users',
};
export const CATEGORIES: CategorySettings[] = [
    USERS_CATEGORY,
];
