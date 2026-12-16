import { Component, computed, inject, input, signal } from '@angular/core';
import { ServerRoleFormComponent } from './server-role-form/server-role-form.component';
import { Role } from '../../../models/server';
import { ServersService } from '../../../services/servers-service';
import { rxResource } from '@angular/core/rxjs-interop';

@Component({
  imports: [ServerRoleFormComponent],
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
  private selectedRoleId = signal<string | null>(null);

  protected selectedRole = computed(() =>
    this.roles().find((r) => r.id === this.selectedRoleId()) ?? this.roles()[0] ?? null
  );

  protected selectRole(id: string) {
    this.selectedRoleId.set(id);
  }
}
