import { Member } from "./user";

export interface ServerSummary {
  id: string;
  name: string;
  avatarUrl: string;
}
export interface ServerDetails extends ServerSummary {
  channels: ChannelSummary[];
  members: Member[];
}

export interface ChannelSummary {
  id: string;
  name: string;
}
export interface ChannelMessage{
  id: string;
  channelId: string;
  senderId: string;
  content: string;
  timestamp: Date;
}
export interface ChannelDetails extends ChannelSummary {
  messages: Array<ChannelMessage>;
}

