import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject, signal } from '@angular/core';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { finalize, forkJoin } from 'rxjs';
import { MembersService } from '../../../../services/members.service';
import { RolesService } from '../../../../services/roles.service';
import { ServersService } from '../../../../services/servers-service';
import { ToastService } from '../../../../services/toast.service';
import { ModalShellComponent } from '../../../modal-shell/modal-shell.component';

export interface MemberRolesDialogData {
  serverId: string;
  userId: string;
  username: string;
}

@Component({
  imports: [TranslocoDirective, ModalShellComponent],
  selector: 'app-member-roles-dialog',
  styleUrl: './member-roles-dialog.component.scss',
  templateUrl: './member-roles-dialog.component.html',
})
export class MemberRolesDialogComponent {
  private dialogRef = inject(DialogRef);
  private serversService = inject(ServersService);
  private rolesService = inject(RolesService);
  private membersService = inject(MembersService);
  private toastService = inject(ToastService);
  private transloco = inject(TranslocoService);
  protected data = inject<MemberRolesDialogData>(DIALOG_DATA);

  protected roles = this.membersService.getRolesAssignableByMe(this.data.serverId);
  private initialIds = this.serversService.getMember(this.data.userId, this.data.serverId)?.roleIds ?? [];
  protected selectedIds = signal(this.initialIds);
  protected saving = signal(false);
  protected error = signal(false);

  protected touched = signal(false);

  protected toggle(roleId: string): void {
    this.touched.set(true);
    this.selectedIds.update((ids) => (ids.includes(roleId) ? ids.filter((id) => id !== roleId) : [...ids, roleId]));
  }

  protected save(): void {
    const { serverId, userId, username } = this.data;
    const selected = this.selectedIds();
    const added = selected.filter((id) => !this.initialIds.includes(id));
    const removed = this.initialIds.filter((id) => !selected.includes(id));

    this.saving.set(true);
    this.error.set(false);
    forkJoin([
      ...added.map((id) => this.rolesService.assignRole(serverId, userId, id)),
      ...removed.map((id) => this.rolesService.removeRole(serverId, userId, id)),
    ]).pipe(finalize(() => this.saving.set(false))).subscribe({
      complete: () => {
        this.toastService.success(this.transloco.translate('settings.members.rolesDialog.success', { username }));
        this.dialogRef.close();
      },
      error: () => this.error.set(true),
    });
  }

  protected cancel(): void {
    this.dialogRef.close();
  }
}
