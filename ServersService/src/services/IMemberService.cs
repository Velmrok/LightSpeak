using Common.Dto;

namespace ServersService.src.services;

public interface IMemberService
{
    Task<CallResult> KickMemberAsync(string serverId, string userId, string targetUserId, CancellationToken ct);
    Task<CallResult> BanMemberAsync(string serverId, string userId, string targetUserId, CancellationToken ct);
}
