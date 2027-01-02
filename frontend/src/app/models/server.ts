import { Member } from "./user";

export interface ServerSummary {
  id: string;
  name: string;
  avatarUrl: string;
}
export interface ServerDetails extends ServerSummary {
  channels: ChannelSummary[];
  members: Member[];
  myPermissions: Permission[];
  roles: Role[];
}

export interface ChannelSummary {
  id: string;
  name: string;
}
export interface ChannelMessage{
  id: string;
  channelId: string;
  sender: SenderSnapshot;
  content: string;
  timestamp: string;
}
export interface SenderSnapshot{
  id: string;
  username: string;
  avatarUrl: string | null;
  isDeleted: boolean;
}
export interface ChannelDetails extends ChannelSummary {
  messages: ChannelMessage[];
}

export interface MessagesPage {
  messages: ChannelMessage[];
  hasMore: boolean;
}

export interface ChannelState {
  messages: ChannelMessage[]; 
  initialized: boolean;
  hasMore: boolean;
  loading: boolean;
  error: string | null;
}
export interface Role {
  id: string;
  name: string;
  priority: number;
  permissions: Permission[];
  color: string;
}
export interface Ban {
  userId: string;
  username: string;
  avatarUrl: string;
  bannedById: string;
  createdAt: string;
}
export interface Invite {
  code: string;
  url: string;
  createdById: string;
  createdByUsername: string;
  createdAt: string;
  expiresAt: string;
}
export interface PatchRoleRequest {
  newName?: string;
  newColor?: string;
  addedPermissions?: Permission[];
  removedPermissions?: Permission[];
}

export const INITIAL_CHANNEL_STATE: ChannelState = {
  messages: [], initialized: false, hasMore: true, loading: false, error: null,
};
export type Permission = 'WriteOnChannel' | 'ReadOnChannel' | 'ManageChannels' | 'ManageRoles' | 'KickMembers' | 'BanMembers' | 'UnbanMembers' | 'ManageInvites';
export const ALL_PERMISSIONS: Permission[] = ['ReadOnChannel', 'WriteOnChannel', 'ManageChannels', 'ManageRoles', 'KickMembers', 'BanMembers', 'UnbanMembers', 'ManageInvites'];

export const OWNER_ROLE_NAME = 'Owner';
export const EVERYONE_ROLE_NAME = 'Everyone';
