import { Component,  input } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-channel-button',
  styleUrl: './channel-button.component.scss',
  templateUrl: './channel-button.component.html',
})
export class ChannelButtonComponent {
  public serverId = input.required<string>();
  public channelId = input.required<string>();
  public name = input.required<string>();


}
