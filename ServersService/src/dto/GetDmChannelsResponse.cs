
using Common.Dto;

namespace ServersService.src.dto;
public record DmChannelSummary(
    string Id,
    UserSummary User
);
public record GetDmChannelsResponse(IEnumerable<DmChannelSummary> Channels);