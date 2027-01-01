import { inject, Service } from '@angular/core';
import { MessagesStoreService } from '../messages-store.service';
import { HubConnectionService } from './hub-connection.service';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';

@Service()
export class MessagesRealtimeHandlerService {
    private hub = inject(HubConnectionService);
    private store = inject(MessagesStoreService);
    
    constructor() {
        this.hub.on('MessageCreated')
            .subscribe((message) => this.store.addIncoming(message));

        this.hub.onReconnected(() => {
            this.store.clear();
        });
        this.hub.onDisconnected(() => {
            this.store.clear();
        });
    }
}
