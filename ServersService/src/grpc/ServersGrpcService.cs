
using Grpc.Core;
using Protos;
using ServersService.src.services;
using Common.Mappers;

namespace ServersService.src.grpc;

public class ServersGrpcService : Protos.ServersService.ServersServiceBase
{
    private readonly IServersApplicationService _serversService;

    public ServersGrpcService(IServersApplicationService serversService)
    {
        _serversService = serversService;
    }

    public override async Task<GetServersResponse> GetServers(GetServersRequest request, ServerCallContext context)
    {
        var userId = request.UserId;
        var serversResponse = await _serversService.GetUserServersAsync(userId, context.CancellationToken);
        if (!serversResponse.IsSuccess)
        {
            throw serversResponse.Error!.ToRpcException();
        }
        var servers = serversResponse.Data!.MapToGrpcDto();
        return servers;
    }
    public override async Task<GetDmChannelsResponse> GetDmChannels(GetDmChannelsRequest request, ServerCallContext context)
    {
        var userId = request.UserId;
        var dmChannelsResponse = await _serversService.GetDmChannelsAsync(userId, context.CancellationToken);
        if (!dmChannelsResponse.IsSuccess)
        {
            throw dmChannelsResponse.Error!.ToRpcException();
        }
        var dmChannels = dmChannelsResponse.Data!.MapToGrpcDto();
        return dmChannels;
    }
}