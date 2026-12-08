using Common.Dto;

namespace ServersService.src.dto;

public record GetServerDetailsResponse(string Id, string Name, string AvatarUrl, List<ChannelSummary> Channels, List<UserSummary> Members);