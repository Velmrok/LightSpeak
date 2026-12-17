import { Component, computed, inject, input, signal } from '@angular/core';
import { ServerRoleFormComponent } from './server-role-form/server-role-form.component';
import { Role } from '../../../models/server';
import { ServersService } from '../../../services/servers-service';
import { rxResource } from '@angular/core/rxjs-interop';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  imports: [ServerRoleFormComponent, TranslocoDirective],
  selector: 'app-server-roles-settings',
  styleUrl: './server-roles-settings.component.scss',
  templateUrl: './server-roles-settings.component.html',
})
export class ServerRolesSettingsComponent {
  private serversService = inject(ServersService);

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
}
