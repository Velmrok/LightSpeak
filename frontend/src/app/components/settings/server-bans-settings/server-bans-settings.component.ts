import { DatePipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { TranslocoDirective, TranslocoService } from '@jsverse/transloco';
import { finalize } from 'rxjs';
import { Ban } from '../../../models/server';
import { MembersService } from '../../../services/members.service';
import { ServersService } from '../../../services/servers-service';
import { ToastService } from '../../../services/toast.service';

@Component({
  imports: [TranslocoDirective, DatePipe],
  selector: 'app-server-bans-settings',
  styleUrl: './server-bans-settings.component.scss',
  templateUrl: './server-bans-settings.component.html',
})
export class ServerBansSettingsComponent {
  private serversService = inject(ServersService);
  private membersService = inject(MembersService);
  private toastService = inject(ToastService);
  private transloco = inject(TranslocoService);

  public serverId = input.required<string>();

  protected canUnban = computed(() => this.serversService.permissionsFor(this.serverId()).has('UnbanMembers'));
  protected unbanningId = signal<string | null>(null);

  protected bans = rxResource({
    params: () => this.serverId(),
    stream: ({ params: id }) => this.membersService.getBans(id),
  });

  protected unban(ban: Ban): void {
    this.unbanningId.set(ban.userId);
    this.membersService
      .unban(this.serverId(), ban.userId)
      .pipe(finalize(() => this.unbanningId.set(null)))
      .subscribe(() => {
        this.bans.update((list) => list?.filter((b) => b.userId !== ban.userId));
        this.toastService.success(this.transloco.translate('settings.bans.success', { username: ban.username }));
      });
  }
}
