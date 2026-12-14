using Common.Dto;




namespace Common.Clients;

public interface IServersClient : ISectionProvider
{
    Task<CallResult<GetUserServersResponse>> GetServersAsync(string userId, CancellationToken cancellationToken);
    Task<CallResult<GetDmChannelsResponse>> GetDmChannelsAsync(string userId, CancellationToken cancellationToken);
}

