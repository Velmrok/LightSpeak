import { Component, input } from '@angular/core';
import { Member } from '../../../models/user';
import { TranslocoDirective } from '@jsverse/transloco';

@Component({
  imports: [TranslocoDirective],
  selector: 'app-members',
  styleUrl: './members.component.scss',
  templateUrl: './members.component.html',
})
export class MembersComponent {
  public members = input.required<Member[]>();

  protected onMemberClick(member: Member): void {
    console.log('Member clicked:', member.id);
  }
}
