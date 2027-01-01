import { TestBed } from '@angular/core/testing';
import { MessagesRealtimeHandlerService } from './messages-realtime-handler.service';

describe('MessagesRealtimeHandlerService', () => {
  let service: MessagesRealtimeHandlerService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MessagesRealtimeHandlerService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
