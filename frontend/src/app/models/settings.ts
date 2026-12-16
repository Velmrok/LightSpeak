import { Permission } from "./server";

export interface CategorySettings {
    nameKey: string;
    icon: string;
    route: string;
    permission?: Permission;
}