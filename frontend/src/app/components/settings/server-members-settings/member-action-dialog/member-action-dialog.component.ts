import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject, signal } from '@angular/core';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { finalize } from 'rxjs';
import { MembersService } from '../../../../services/members.service';
import { ToastService } from '../../../../services/toast.service';
import { ModalShellComponent } from '../../../modal-shell/modal-shell.component';

export type MemberActionType = 'kick' | 'ban';

export interface MemberActionDialogData {
  serverId: string;
  userId: string;
  username: string;
  action: MemberActionType;
}

@Component({
  imports: [TranslocoDirective, ModalShellComponent],
  selector: 'app-member-action-dialog',
  styleUrl: './member-action-dialog.component.scss',
  templateUrl: './member-action-dialog.component.html',
})
export class MemberActionDialogComponent {
  private dialogRef = inject<DialogRef<boolean>>(DialogRef);
  private membersService = inject(MembersService);
  private toastService = inject(ToastService);
  private transloco = inject(TranslocoService);
  protected data = inject<MemberActionDialogData>(DIALOG_DATA);

  protected loading = signal(false);
  protected error = signal(false);

  protected confirm(): void {
    const { serverId, userId, username, action } = this.data;
    const request = action === 'kick'
      ? this.membersService.kick(serverId, userId)
      : this.membersService.ban(serverId, userId);

    this.loading.set(true);
    this.error.set(false);
    request.pipe(finalize(() => this.loading.set(false))).subscribe({
      next: () => {
        this.toastService.success(this.transloco.translate(`settings.members.${action}Dialog.success`, { username }));
        this.dialogRef.close(true);
      },
      error: () => this.error.set(true),
    });
  }

  protected cancel(): void {
    this.dialogRef.close(false);
  }
}
