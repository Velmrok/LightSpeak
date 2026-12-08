import { Component, input } from '@angular/core';
import { Member } from '../../../models/user';

@Component({
  imports: [],
  selector: 'app-members',
  styleUrl: './members.component.scss',
  templateUrl: './members.component.html',
})
export class MembersComponent {
  public members = input.required<Member[]>();
}
