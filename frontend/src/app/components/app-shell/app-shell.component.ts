import { Component, inject } from '@angular/core';
import { HeaderComponent } from '../header/header.component';
import { RouterOutlet } from '@angular/router';
import { MessagesRealtimeHandlerService } from '../../services/realtime/messages-realtime-handler.service';
import { HubConnectionService } from '../../services/realtime/hub-connection.service';


@Component({
  imports: [HeaderComponent, RouterOutlet],
  selector: 'app-app-shell',
  styleUrl: './app-shell.component.scss',
  templateUrl: './app-shell.component.html',
})
export class AppShellComponent {
  private hub = inject(HubConnectionService);
  

  constructor() {
    inject(MessagesRealtimeHandlerService);
    void this.hub.start();
  }
}
