import { Component, inject, input } from '@angular/core';
import { ChannelService } from '../../../../services/channel-service';

@Component({
  imports: [],
  selector: 'app-channel-button',
  styleUrl: './channel-button.component.scss',
  templateUrl: './channel-button.component.html',
  host: {
    '[class.selected]': 'selected()',
  },
})
export class ChannelButtonComponent {
  private readonly channelService = inject(ChannelService);
  public id = input.required<string>();
  public name = input.required<string>();

  public selected = input.required<boolean>();

  protected onClick(): void {

    this.channelService.selectChannel(this.id());
  }
}
