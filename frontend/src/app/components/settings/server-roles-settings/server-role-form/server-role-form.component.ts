import { Component, input } from '@angular/core';
import { Role } from '../../../../models/server';

@Component({
  imports: [],
  selector: 'app-server-role-form',
  styleUrl: './server-role-form.component.scss',
  templateUrl: './server-role-form.component.html',
})
export class ServerRoleFormComponent {
  public role = input.required<Role>();
}
