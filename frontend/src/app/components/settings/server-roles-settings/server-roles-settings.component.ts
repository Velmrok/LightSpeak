import { Component, computed, inject, input, signal } from '@angular/core';
import { ServerRoleFormComponent } from './server-role-form/server-role-form.component';
import { EVERYONE_ROLE_NAME, OWNER_ROLE_NAME, Role } from '../../../models/server';
import { ServersService } from '../../../services/servers-service';
import { TranslocoDirective } from '@jsverse/transloco';
import { AuthService } from '../../../services/auth-service';
import { RolesService } from '../../../services/roles.service';
import { CdkDrag, CdkDragDrop, CdkDropList, moveItemInArray } from '@angular/cdk/drag-drop';

@Component({
  imports: [ServerRoleFormComponent, TranslocoDirective,CdkDropList, CdkDrag],
  selector: 'app-server-roles-settings',
  styleUrl: './server-roles-settings.component.scss',
  templateUrl: './server-roles-settings.component.html',
})
export class ServerRolesSettingsComponent {
  private serversService = inject(ServersService);
  private authService = inject(AuthService);
  private rolesService = inject(RolesService);

  protected myTopRole = computed(() => {
    const userId = this.authService.getUser()?.id;
    const member = userId ? this.serversService.getMember(userId, this.serverId()) : null;
    return member ? this.rolesService.getMemberRoles(this.serverId(), member)[0] ?? null : null;
  });

  private myTopIndex = computed(() => {
    const top = this.myTopRole();
    return top ? this.roles().findIndex((r) => r.id === top.id) : this.roles().length;
  });
  public serverId = input.required<string>();

  protected roles = computed(() =>
    this.serversService.getServerDetails(this.serverId())?.roles ?? []
  );
  protected creating = signal(false);
  private selectedRoleId = signal<string | null>(null);

  protected selectedRole = computed(() =>
    this.roles().find((r) => r.id === this.selectedRoleId()) ?? this.roles()[0] ?? null
  );

  protected selectRole(id: string): void {
    this.creating.set(false);
    this.selectedRoleId.set(id);
  }

  protected startCreating(): void {
    this.creating.set(true);
  }

  protected stopCreating(): void {
    this.creating.set(false);
  }

  protected isLocked(role: Role): boolean {
    return role.name === OWNER_ROLE_NAME || role.name === EVERYONE_ROLE_NAME;
  }
  protected canDrag(role: Role, index: number): boolean {
    return index > this.myTopIndex() &&  !this.isLocked(role);
  }

  protected canDropAt = (index: number): boolean =>
    index > this.myTopIndex() && index < this.roles().length - 1;

  protected onDrop(event: CdkDragDrop<Role[]>): void {
    if (event.previousIndex === event.currentIndex) return;

    const ordered = [...this.roles()];
    moveItemInArray(ordered, event.previousIndex, event.currentIndex);
    console.log('Reordering roles:', ordered.map((r) => r.name));
    this.rolesService.reorderRoles(this.serverId(), ordered.map((r) => r.id)).subscribe();
  }
}
