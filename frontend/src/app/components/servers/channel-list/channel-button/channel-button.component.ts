import { Component, input } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-channel-button',
  styleUrl: './channel-button.component.scss',
  templateUrl: './channel-button.component.html',
})
export class ChannelButtonComponent {
  public name = input.required<string>();
}
