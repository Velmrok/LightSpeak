using Common.Dto;
using ServersService.src.dto;

namespace ServersService.src.services;

public interface IInviteService
{
    Task<CallResult<InviteDto>> CreateInviteAsync(string serverId, string userId, CreateInviteRequest request, CancellationToken ct);
    Task<CallResult<GetInvitesResponse>> GetInvitesAsync(string serverId, CancellationToken ct);
    Task<CallResult> CancelInviteAsync(string serverId, string code, CancellationToken ct);
}
