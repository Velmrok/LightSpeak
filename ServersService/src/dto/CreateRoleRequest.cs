using ServersService.src.permissions;

namespace ServersService.src.dto;
public record CreateRoleRequest(string Name,int Priority,string Color,List<Permission> Permissions);