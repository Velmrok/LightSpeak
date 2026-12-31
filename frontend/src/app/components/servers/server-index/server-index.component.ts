import { Component, computed, effect, inject, input } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ChannelService } from '../../../services/channel-service';
import { ServersService } from '../../../services/servers-service';
import { TranslocoDirective } from '@jsverse/transloco';
import { ChannelCreateFormComponent, ChannelCreateFormData } from '../channel-create-form/channel-create-form.component';
import { Dialog } from '@angular/cdk/dialog';

@Component({
  imports: [TranslocoDirective],
  selector: 'app-server-index',
  styleUrl: './server-index.component.scss',
  templateUrl: './server-index.component.html',
})
export class ServerIndexComponent {
  public serverId = input.required<string>();
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private channelService = inject(ChannelService);
  private serversService = inject(ServersService);
  protected server = computed(() => this.serversService.getServerDetails(this.serverId()));
  protected perms = computed(() => this.serversService.permissionsFor(this.serverId()));
  private dialog = inject(Dialog);

  public constructor() {
    effect(() => {
      const target = this.channelService.lastChannel(this.serverId()) ?? this.server()?.channels[0]?.id;
      if (target) this.router.navigate([target], { relativeTo: this.route.parent, replaceUrl: true });
    });
  }

  protected open(): void {
    this.dialog.open<boolean, ChannelCreateFormData>(ChannelCreateFormComponent, {
      data: { serverId: this.serverId() },
      backdropClass: 'app-backdrop',
    });
  }

}