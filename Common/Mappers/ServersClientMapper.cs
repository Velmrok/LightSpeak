using Common.Dto;

namespace Common.Mappers;

public static class ServersClientMapper
{
    public static GetUserServersResponse MapToDomainDto(this Protos.GetServersResponse response)
    {
        return new (
            Servers: [.. response.Servers.Select(s => new ServerSummary(s.Id, s.Name, s.AvatarUrl))]
        );
    }
    public static Protos.GetServersResponse MapToGrpcDto(this GetUserServersResponse response)
    {
        return new ()
        {
            Servers = { response.Servers.Select(s => new Protos.ServerSummary { Id = s.Id, Name = s.Name, AvatarUrl = s.AvatarUrl }) }
        };
    }

    public static GetDmChannelsResponse MapToDomainDto(this Protos.GetDmChannelsResponse response)
    {
        return new (
            Channels: [.. response.Channels.Select(c => new DmChannelSummary(
                Id: c.Id,
                User: new SenderSnapshot(c.User.Id, c.User.Username, c.User.AvatarUrl, c.User.IsDeleted),
                LastMessage: new MessageSummary(
                    SenderId: c.LastMessage.SenderId,
                    Content: c.LastMessage.Content,
                    Timestamp: c.LastMessage.Timestamp.ToDateTime()
                )
            ))]
        );
    }
    public static Protos.GetDmChannelsResponse MapToGrpcDto(this GetDmChannelsResponse response)
    {
        return new ()
        {
            Channels = { response.Channels.Select(c => new Protos.DmChannelSummary
            {
                Id = c.Id,
                User = new Protos.DmUser
                {
                    Id = c.User.Id,
                    Username = c.User.Username,
                    AvatarUrl = c.User.AvatarUrl,
                    IsDeleted = c.User.IsDeleted
                },
                LastMessage = new Protos.LastMessage
                {
                    SenderId = c.LastMessage.SenderId,
                    Content = c.LastMessage.Content,
                    Timestamp = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(c.LastMessage.Timestamp.ToUniversalTime())
                }
            }) }
        };
    }
}