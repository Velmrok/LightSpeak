import { DmChannelSummary } from "./dm";
import { Section } from "./section";
import { ServerSummary } from "./server";
import { User } from "./user";

export interface HomeDto{
    servers: ServerSummary[] | null;
    friends: User[] | null;
    dmChannels: DmChannelSummary[] | null;
}


export interface HomeView {
  servers: Section<ServerSummary[]>;
  friends: Section<User[]>;
  dmChannels: Section<DmChannelSummary[]>;
} 