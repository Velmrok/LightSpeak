import { Component,  Input } from '@angular/core';
import { ChannelSummary } from '../../../models/server';
import { ChannelButtonComponent } from './channel-button/channel-button.component';

@Component({
  imports: [ChannelButtonComponent],
  selector: 'app-channel-list',
  styleUrl: './channel-list.component.scss',
  templateUrl: './channel-list.component.html',
})
export class ChannelListComponent {
  @Input() public channelList: ChannelSummary[] = [];
}
