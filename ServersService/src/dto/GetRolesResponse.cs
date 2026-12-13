using ServersService.src.permissions;

namespace ServersService.src.dto;

public record GetRolesResponse(List<RoleDto> Roles);
public record RoleDto(string Id, string Name, int Priority,string Color, List<Permission> Permissions);