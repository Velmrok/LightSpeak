import { Component, Input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { ServerSummary } from '../../../../models/server';


@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-server-avatar',
  styleUrl: './server-avatar.component.scss',
  templateUrl: './server-avatar.component.html',
})
export class ServerAvatarComponent {
  @Input() public serverSummary : ServerSummary = { id: '', name: '', avatarUrl: '' };
  public avatarUrl(): string {
      return this.serverSummary.avatarUrl;
  }

  public trimmedServerName(): string {
      return this.serverSummary.name.substring(0, 7);
  }
}
