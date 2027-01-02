import { Dialog } from '@angular/cdk/dialog';
import { Component, computed, inject, input, signal } from '@angular/core';
import { TranslocoDirective } from '@jsverse/transloco';
import { Member } from '../../../models/user';
import { MembersService } from '../../../services/members.service';
import { RolesService } from '../../../services/roles.service';
import { ServersService } from '../../../services/servers-service';
import { MemberActionDialogComponent, MemberActionDialogData, MemberActionType } from './member-action-dialog/member-action-dialog.component';
import { MemberRolesDialogComponent, MemberRolesDialogData } from './member-roles-dialog/member-roles-dialog.component';

@Component({
  imports: [TranslocoDirective],
  selector: 'app-server-members-settings',
  styleUrl: './server-members-settings.component.scss',
  templateUrl: './server-members-settings.component.html',
})
export class ServerMembersSettingsComponent {
  private dialog = inject(Dialog);
  private serversService = inject(ServersService);
  private rolesService = inject(RolesService);
  private membersService = inject(MembersService);

  public serverId = input.required<string>();

  protected query = signal('');

  private permissions = computed(() => this.serversService.permissionsFor(this.serverId()));
  protected canManageRoles = computed(() => this.permissions().has('ManageRoles'));
  protected canKick = computed(() => this.permissions().has('KickMembers'));
  protected canBan = computed(() => this.permissions().has('BanMembers'));

  protected members = computed(() => {
    const serverId = this.serverId();
    const query = this.query().trim().toLowerCase();

    return this.membersService
      .getMembers(serverId)
      .filter((m) => m.username.toLowerCase().includes(query))
      .map((m) => ({
        member: m,
        color: this.rolesService.getMemberColor(serverId, m.id),
        canBeManagedByMe: this.membersService.canBeManagedByMe(serverId, m),
        canBeModeratedByMe: this.membersService.canBeModeratedByMe(serverId, m),
      }));
  });

  protected onSearch(event: Event): void {
    this.query.set((event.target as HTMLInputElement).value);
  }

  protected openRoles(member: Member): void {
    this.dialog.open<void, MemberRolesDialogData>(MemberRolesDialogComponent, {
      backdropClass: 'app-backdrop',
      data: { serverId: this.serverId(), userId: member.id, username: member.username },
    });
  }

  protected openAction(member: Member, action: MemberActionType): void {
    this.dialog.open<boolean, MemberActionDialogData>(MemberActionDialogComponent, {
      backdropClass: 'app-backdrop',
      data: { serverId: this.serverId(), userId: member.id, username: member.username, action },
    });
  }
}
