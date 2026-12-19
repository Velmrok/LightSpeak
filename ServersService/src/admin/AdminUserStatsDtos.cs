namespace ServersService.src.admin;

public record AdminUserServerItem(
    string Id,
    string Name,
    string AvatarUrl,
    int MemberCount,
    bool IsOwner,
    IReadOnlyList<string> Roles,
    int MessageCount);

public record AdminUserStatsResponse(
    int ServerCount,
    int OwnedServerCount,
    int DmChannelCount,
    int MessageCount,
    int ServerMessageCount,
    int DmMessageCount,
    DateTime? FirstMessageAt,
    DateTime? LastMessageAt,
    IReadOnlyList<AdminUserServerItem> Servers);
