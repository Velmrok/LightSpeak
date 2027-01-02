using Common.Dto;

using ServersService.src.dto;

namespace ServersService.src.services;

public interface IServersApplicationService
{
    Task<CallResult<GetServersResponse>> GetServersAsync(GetServersRequest request, string userId, CancellationToken cancellationToken);
    Task<CallResult<GetServerDetailsResponse>> GetServerDetailsAsync(string serverId, string userId, CancellationToken cancellationToken);
    Task<CallResult<GetChannelMessagesResponse>> GetChannelMessagesAsync(string channelId, DateTime? before, string? beforeId, int limit, string userId, CancellationToken cancellationToken);
    Task<CallResult<CreateServerResponse>> CreateServerAsync(CreateServerRequest request,string userId, CancellationToken cancellationToken);
    Task<CallResult<JoinServerResponse>> JoinServerAsync(string code, string userId, CancellationToken cancellationToken);
    Task<CallResult<CreateChannelResponse>> CreateChannelAsync(string serverId, CreateChannelRequest request, string userId, CancellationToken cancellationToken);
    Task<CallResult<string>> GetOrCreateDmChannelAsync(string userId, string targetUserId, CancellationToken cancellationToken);

    Task<CallResult<ChannelMessage>> PostMessageAsync(string channelId, PostMessageRequest request, string userId, CancellationToken cancellationToken);
    Task<CallResult> UpdateUserDataAsync(string userId, string username, string avatarUrl, CancellationToken cancellationToken);
    Task<CallResult> DeleteUserDataAsync(string userId, CancellationToken cancellationToken);

    Task<CallResult<GetUserServersResponse>> GetUserServersAsync(string userId, CancellationToken cancellationToken);
    Task<CallResult<GetDmChannelsResponse>> GetDmChannelsAsync(string userId, CancellationToken cancellationToken);
}