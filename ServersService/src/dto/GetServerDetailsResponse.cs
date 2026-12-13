using Common.Dto;
using ServersService.src.permissions;

namespace ServersService.src.dto;

public record GetServerDetailsResponse(
    string Id,
     string Name,
      string AvatarUrl,
       List<ChannelSummary> Channels,
        List<UserSummary> Members,
        List<Permission> MyPermissions,
        List<RoleDto> Roles);