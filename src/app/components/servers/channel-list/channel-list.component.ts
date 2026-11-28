import { Component,  Input } from '@angular/core';
import { ChannelSummary } from '../../../models/server';

@Component({
  imports: [],
  selector: 'app-channel-list',
  styleUrl: './channel-list.component.scss',
  templateUrl: './channel-list.component.html',
})
export class ChannelListComponent {
  @Input() public channelList: ChannelSummary[] = [];
}
