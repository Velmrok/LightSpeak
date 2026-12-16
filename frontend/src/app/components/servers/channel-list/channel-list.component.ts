import { Component,  computed,  inject,  input } from '@angular/core';
import { ChannelSummary } from '../../../models/server';
import { ChannelButtonComponent } from './channel-button/channel-button.component';
import { ChannelService } from '../../../services/channel-service';
import { AddChannelButtonComponent } from './add-channel-button/add-channel-button.component';
import { ServersService } from '../../../services/servers-service';
import { MatIcon } from '@angular/material/icon';
import { RouterLink } from '@angular/router';

@Component({
  imports: [ChannelButtonComponent, AddChannelButtonComponent, MatIcon, RouterLink],
  selector: 'app-channel-list',
  styleUrl: './channel-list.component.scss',
  templateUrl: './channel-list.component.html',
})
export class ChannelListComponent {
  private readonly channelService = inject(ChannelService);
  public channelList = input.required<ChannelSummary[]>();
  public serverId = input.required<string>();
  public serverName = input.required<string>();
  protected selectedChannelId = computed(() => this.channelService.getSelectedChannel(this.serverId()));
  private serversService = inject(ServersService);
  protected perms = computed(() => this.serversService.permissionsFor(this.serverId()));

}
