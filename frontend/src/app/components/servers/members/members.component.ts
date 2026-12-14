import { Component, computed, inject, input } from '@angular/core';
import { Member } from '../../../models/user';
import { TranslocoDirective } from '@jsverse/transloco';
import { RolesService } from '../../../services/roles.service';

@Component({
  imports: [TranslocoDirective],
  selector: 'app-members',
  styleUrl: './members.component.scss',
  templateUrl: './members.component.html',
})
export class MembersComponent {
  private rolesService = inject(RolesService);
  public readonly serverId = input.required<string>();
  protected rolesToMembers = computed(() => this.rolesService.getRolesToMembers(this.serverId()));
  protected onMemberClick(member: Member): void {
    console.log('Member clicked:', member.id);
  }
}
