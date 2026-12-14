import { Component, signal } from '@angular/core';
import { DmListComponent } from '../../components/home/dm-list/dm-list.component';
import { ChatComponent } from '../../components/home/chat/chat.component';
import { DmChannelSummary } from '../../models/dm';

@Component({
  imports: [DmListComponent, ChatComponent],
  selector: 'app-home-page',
  styleUrl: './home-page.scss',
  templateUrl: './home-page.html',
})
export class HomePage {
  
}
