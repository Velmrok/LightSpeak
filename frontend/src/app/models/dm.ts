import { SenderSnapshot } from "./server";

export interface DmChannelSummary {
    id: string,
    user: SenderSnapshot,
    lastMessage: MessageSummary | null
}
export interface MessageSummary {
    senderId: string,
    content: string,
    timestamp: string
}