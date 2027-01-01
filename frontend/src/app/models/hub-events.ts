import { ChannelMessage} from "./server";



export interface HubEvents {
  MessageCreated: ChannelMessage;
}