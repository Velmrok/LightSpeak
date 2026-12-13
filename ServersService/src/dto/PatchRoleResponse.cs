using ServersService.src.permissions;

namespace ServersService.src.dto;

public record PatchRoleResponse(string RoleId, string Name, string Color, List<Permission> Permissions);