import { Permission } from "../models/server";


export class PermissionSet {
    private readonly set: ReadonlySet<Permission>;

    public constructor(perms: Permission[]) {
        this.set = new Set(perms);
    }

    public has(perm: Permission): boolean {
        return this.set.has(perm);
    }

    public hasAll(...perms: Permission[]): boolean {
        return perms.every((p) => this.set.has(p));
    }
}
export const NO_PERMISSIONS = new PermissionSet([]);