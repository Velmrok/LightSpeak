import { Component, inject, signal } from '@angular/core';
import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { TranslocoDirective } from '@jsverse/transloco';
import { finalize } from 'rxjs';
import { AdminPanelService } from '../../../../services/admin-panel.service';
import { ModalShellComponent } from '../../../modal-shell/modal-shell.component';

export interface AdminUserDeleteDialogData {
  userId: string;
  username: string;
}

@Component({
  imports: [TranslocoDirective, ModalShellComponent],
  selector: 'app-admin-user-delete-dialog',
  styleUrl: './admin-user-delete-dialog.component.scss',
  templateUrl: './admin-user-delete-dialog.component.html',
})
export class AdminUserDeleteDialogComponent {
  private dialogRef = inject<DialogRef<boolean>>(DialogRef);
  private adminPanelService = inject(AdminPanelService);
  protected data = inject<AdminUserDeleteDialogData>(DIALOG_DATA);

  protected loading = signal(false);
  protected error = signal(false);

  protected confirm(): void {
    this.loading.set(true);
    this.error.set(false);
    this.adminPanelService
      .deleteUser(this.data.userId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: () => this.dialogRef.close(true),
        error: () => this.error.set(true),
      });
  }

  protected cancel(): void {
    this.dialogRef.close(false);
  }
}
