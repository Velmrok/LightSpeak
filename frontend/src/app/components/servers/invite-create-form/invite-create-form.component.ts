import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { Component, inject, signal } from '@angular/core';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { finalize } from 'rxjs';
import { ServersService } from '../../../services/servers-service';
import { ToastService } from '../../../services/toast.service';
import { ModalShellComponent } from '../../modal-shell/modal-shell.component';

export interface InviteCreateFormData {
  serverId: string;
}

export const INVITE_LIFETIMES_MINUTES = [30, 60, 360, 720, 1440, 10080, 43200];

@Component({
  imports: [TranslocoDirective, ModalShellComponent],
  selector: 'app-invite-create-form',
  styleUrl: './invite-create-form.component.scss',
  templateUrl: './invite-create-form.component.html',
})
export class InviteCreateFormComponent {
  private dialogRef = inject(DialogRef);
  private data = inject<InviteCreateFormData>(DIALOG_DATA);
  private serversService = inject(ServersService);
  private toastService = inject(ToastService);
  private transloco = inject(TranslocoService);

  protected lifetimes = INVITE_LIFETIMES_MINUTES;
  protected lifetime = signal(1440);
  protected url = signal<string | null>(null);
  protected loading = signal(false);
  protected error = signal(false);

  protected onLifetimeChange(event: Event): void {
    this.lifetime.set(Number((event.target as HTMLSelectElement).value));
  }

  protected generate(): void {
    this.loading.set(true);
    this.error.set(false);
    this.serversService
      .createInvite(this.data.serverId, this.lifetime())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (invite) => this.url.set(invite.url),
        error: () => this.error.set(true),
      });
  }

  protected copy(): void {
    const url = this.url();
    if (!url) return;

    void navigator.clipboard.writeText(url).then(() =>
      this.toastService.success(this.transloco.translate('invites.create.copied'))
    );
  }

  protected close(): void {
    this.dialogRef.close();
  }
}
