import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslocoDirective } from '@jsverse/transloco';
import { finalize, Observable } from 'rxjs';
import { ALL_PERMISSIONS, EVERYONE_ROLE_NAME, OWNER_ROLE_NAME, Permission, Role } from '../../../../models/server';
import { RolesService } from '../../../../services/roles.service';

export interface RoleFormValue {
  name: string;
  color: string;
  permissions: Permission[];
}
  
@Component({
  imports: [ReactiveFormsModule, TranslocoDirective],
  selector: 'app-server-role-form',
  styleUrl: './server-role-form.component.scss',
  templateUrl: './server-role-form.component.html',
})
export class ServerRoleFormComponent {
  private fb = inject(NonNullableFormBuilder);
  private rolesService = inject(RolesService);

  public serverId = input.required<string>();
  public role = input<Role | null>(null);

  public saved = output<void>();
  public cancelled = output<void>();

  protected allPermissions = ALL_PERMISSIONS;
  protected isCreate = computed(() => this.role() === null);
  protected saving = signal(false);
  protected error = signal(false);

  protected form = this.fb.group({
    name: ['', [Validators.required, Validators.maxLength(32)]],
    color: ['#e2e2e2'],
    permissions: this.fb.group({
      ReadOnChannel: [false],
      WriteOnChannel: [false],
      ManageChannels: [false],
      ManageRoles: [false],
      KickMembers: [false],
      BanMembers: [false],
      UnbanMembers: [false],
      ManageInvites: [false],
    }),
  });

  public constructor() {
    effect(() => {
      const role = this.role();
      this.error.set(false);
      this.resetForm(role);
      this.applyLocks(role);
    });
  }

  protected save(): void {
    if (this.form.invalid) return;

    const role = this.role();
    const request = role ? this.update(role) : this.create();

    this.saving.set(true);
    this.error.set(false);
    request.pipe(finalize(() => this.saving.set(false))).subscribe({
      next: () => this.saved.emit(),
      error: () => this.error.set(true),
    });
  }

  protected cancel(): void {
    if (this.isCreate()) {
      this.cancelled.emit();
      
return;
    }
    this.resetForm(this.role());
  }

  private create(): Observable<void> {
    const { name, color } = this.form.getRawValue();
    
return this.rolesService.createRole(
      this.serverId(),
      name,
      this.nextPriority(),
      color,
      this.selectedPermissions()
    );
  }

  private update(role: Role): Observable<void> {
    const { name, color } = this.form.getRawValue();
    const selected = this.selectedPermissions();
    
return this.rolesService.patchRole(this.serverId(), role.id, {
      newName: name !== role.name ? name : undefined,
      newColor: color !== role.color ? color : undefined,
      addedPermissions: selected.filter((p) => !role.permissions.includes(p)),
      removedPermissions: role.permissions.filter((p) => !selected.includes(p)),
    });
  }

  private selectedPermissions(): Permission[] {
    const { permissions } = this.form.getRawValue();
    
return this.allPermissions.filter((p) => permissions[p]);
  }

  private nextPriority(): number {
    const roles = this.rolesService.getRoles(this.serverId());
    
return roles.length ? Math.max(...roles.map((r) => r.priority)) + 1 : 0;
  }

  private resetForm(role: Role | null): void {
    const permissions = role?.permissions ?? [];
    this.form.reset({
      name: role?.name ?? '',
      color: role?.color ?? '#e2e2e2',
      permissions: {
        ReadOnChannel: permissions.includes('ReadOnChannel'),
        WriteOnChannel: permissions.includes('WriteOnChannel'),
        ManageChannels: permissions.includes('ManageChannels'),
        ManageRoles: permissions.includes('ManageRoles'),
        KickMembers: permissions.includes('KickMembers'),
        BanMembers: permissions.includes('BanMembers'),
        UnbanMembers: permissions.includes('UnbanMembers'),
        ManageInvites: permissions.includes('ManageInvites'),
      },
    });
  }

  private applyLocks(role: Role | null): void {
    this.form.enable();
    if (!role) return;

    if (role.name === OWNER_ROLE_NAME) {
      this.form.disable();
      
return;
    }
    if (role.name === EVERYONE_ROLE_NAME) {
      this.form.controls.name.disable();
    }
  }
}