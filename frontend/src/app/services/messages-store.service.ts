import { HttpClient, HttpParams } from "@angular/common/http";
import { computed, inject, Service, Signal, signal } from "@angular/core";
import { ChannelMessage, ChannelState, INITIAL_CHANNEL_STATE, MessagesPage } from "../models/server";
import { firstValueFrom, map, Observable } from "rxjs";
import { ApiResponse } from "../models/api.response";



const PAGE_SIZE = 30;

@Service()
export class MessagesStoreService {
  private http = inject(HttpClient);


  private readonly states = signal<ReadonlyMap<string, ChannelState>>(new Map());
  private readonly statesCacheVersionSignal = signal(0);
  public readonly statesCacheVersion = this.statesCacheVersionSignal.asReadonly();

  private readonly scrollPositions = new Map<string, number>();
  private readonly drafts = signal<ReadonlyMap<string, string>>(new Map());

  public select(channelId: Signal<string>): Signal<ChannelState> {

    return computed(() => this.states().get(channelId()) ?? INITIAL_CHANNEL_STATE);
  }

  public snapshot(channelId: string): ChannelState {

    return this.states().get(channelId) ?? INITIAL_CHANNEL_STATE;
  }

  public async loadOlder(channelId: string): Promise<boolean> {
    const current = this.snapshot(channelId);

    if (current.loading || !current.hasMore) return false;

    this.patch(channelId, () => ({ loading: true, error: null }));
    const oldest = current.messages.at(0);

    try {
      const page = await firstValueFrom(this.fetchPage(channelId, oldest));
      const olderChronological = [...page.messages];

      this.patch(channelId, (state) => ({
        messages: dedupeById([...olderChronological, ...state.messages]),
        hasMore: page.hasMore,
        initialized: true,
        loading: false,
      }));

      return true;
    } catch {
      this.patch(channelId, () => ({ loading: false, error: 'chat.loadError' }));

      return false;
    }
  }

  public addIncoming(message: ChannelMessage): void {
    this.patch(message.channelId, (state) => {
      const oldest = state.messages.at(0);

      if (oldest && state.hasMore && compareMessages(message, oldest) < 0) return {};

      return { messages: insertChronologically(state.messages, message) };
    });
  }
  public draft(channelId: string): string {
    return this.drafts().get(channelId) ?? '';
  }

  public setDraft(channelId: string, text: string): void {
    this.drafts.update((all) => new Map(all).set(channelId, text));
  }

  public async send(channelId: string, content: string): Promise<ChannelMessage> {
    const res = await firstValueFrom(
      this.http.post<ApiResponse<ChannelMessage>>(
        `/api/servers/channels/${channelId}/messages`, { content })
    );
    this.addIncoming(res.data);
    
return res.data;
  }


  public rememberScroll(channelId: string, distanceFromBottom: number): void {
    this.scrollPositions.set(channelId, distanceFromBottom);
  }

  public savedScroll(channelId: string): number {
    return this.scrollPositions.get(channelId) ?? 0;
  }

  private fetchPage(channelId: string, before: ChannelMessage | undefined) : Observable<MessagesPage> {
    let params = new HttpParams().set('limit', PAGE_SIZE);
    if (before) {
      params = params.set('before', before.timestamp).set('beforeId', before.id);
    }

    return this.http
      .get<ApiResponse<MessagesPage>>(`/api/servers/channels/${channelId}/messages`, { params })
      .pipe(map((res) => res.data));
  }

  private patch(channelId: string, change: (state: ChannelState) => Partial<ChannelState>): void {
    this.states.update((all) => {
      const previous = all.get(channelId) ?? INITIAL_CHANNEL_STATE;
      const next = new Map(all);
      next.set(channelId, { ...previous, ...change(previous) });

      return next;
    });
  }
  public clear(): void {
    this.states.set(new Map());
    this.scrollPositions.clear();
    this.statesCacheVersionSignal.update((v) => v + 1);
  }
}

function dedupeById(messages: ChannelMessage[]): ChannelMessage[] {
  const seen = new Set<string>();

  return messages.filter((m) => !seen.has(m.id) && seen.add(m.id));
}
function insertChronologically(list: ChannelMessage[], msg: ChannelMessage): ChannelMessage[] {
  if (list.some((m) => m.id === msg.id)) return list; 

  let i = list.length;
  while (i > 0 && compareMessages(list[i - 1], msg) > 0) i--; 

  return [...list.slice(0, i), msg, ...list.slice(i)];
}

function compareMessages(a: ChannelMessage, b: ChannelMessage): number {
  const byTime = Date.parse(a.timestamp) - Date.parse(b.timestamp);
  if (byTime !== 0) {
    
    return byTime;
  }
  if (a.id === b.id) {

    return 0;
  }
  const byId =  a.id < b.id ? -1 : 1;

  return byId;
}