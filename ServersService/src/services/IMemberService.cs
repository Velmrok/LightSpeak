using Common.Dto;
using ServersService.src.dto;

namespace ServersService.src.services;

public interface IMemberService
{
    Task<CallResult> KickMemberAsync(string serverId, string userId, string targetUserId, CancellationToken ct);
    Task<CallResult> BanMemberAsync(string serverId, string userId, string targetUserId, CancellationToken ct);
    Task<CallResult<GetBansResponse>> GetBansAsync(string serverId, string userId, CancellationToken ct);
    Task<CallResult> UnbanMemberAsync(string serverId, string targetUserId, CancellationToken ct);
}
