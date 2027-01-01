import { Service, signal } from '@angular/core';
import { HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';
import { defer, Observable, retry, Subscription, tap } from 'rxjs';
import { HubEvents } from '../../models/hub-events';

@Service()
export class HubConnectionService {
  private connection = new HubConnectionBuilder()
    .withUrl('/api/hubs/app')
    .withAutomaticReconnect({
      nextRetryDelayInMilliseconds: (context) =>
        Math.min(context.previousRetryCount * 2000, 30000),
    })
    .configureLogging(LogLevel.Warning)
    .build();
  private readonly RETRY_DELAY_MS = 5000;
  private startSubscription: Subscription | null = null;
  private readonly stateSignal = signal<HubConnectionState>(HubConnectionState.Disconnected);
  public readonly state = this.stateSignal.asReadonly();

  constructor() {
    this.connection.onreconnecting(() => this.stateSignal.set(HubConnectionState.Reconnecting));
    this.connection.onreconnected(() => this.stateSignal.set(HubConnectionState.Connected));
    this.connection.onclose(() => this.stateSignal.set(HubConnectionState.Disconnected));
  }

  public start(): void {
    if (this.startSubscription) return;

    this.startSubscription = defer(() => {
      this.stateSignal.set(HubConnectionState.Connecting);
      
      return this.connection.start();
    })
      .pipe(
        tap({ error: () => this.stateSignal.set(HubConnectionState.Disconnected) }),
        retry({ delay: this.RETRY_DELAY_MS }),
      )
      .subscribe(() => this.stateSignal.set(HubConnectionState.Connected));
  }

  public async stop(): Promise<void> {
    this.startSubscription?.unsubscribe();
    this.startSubscription = null;
    if (this.connection.state === HubConnectionState.Disconnected) return;
    await this.connection.stop();
  }

  public on<K extends keyof HubEvents>(event: K): Observable<HubEvents[K]> {
    return new Observable<HubEvents[K]>((subscriber) => {
      const handler = (payload: HubEvents[K]) => subscriber.next(payload);
      this.connection.on(event, handler);
      return () => this.connection.off(event, handler);
    });
  }
  public onReconnected(handler: () => void): void {
    this.connection.onreconnected(handler);
  }
  public onDisconnected(handler: () => void): void {
    this.connection.onclose(handler);
  }
}
