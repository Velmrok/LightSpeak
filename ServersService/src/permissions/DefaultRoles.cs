using ServersService.src.models;
using ServersService.src.permissions;

namespace ServersService.src;

public static class DefaultRoles
{
    public const string EveryoneRoleName = "Everyone";
    public const string OwnerRoleName = "Owner";
    public const Permission EveryonePermissions = Permission.ReadOnChannel | Permission.WriteOnChannel;
    public static Role CreateEveryone(string serverId) => new()
    {
        Name = EveryoneRoleName,
        Permissions = EveryonePermissions,
        ServerId = serverId,
        Priority = 1,
        Color = "#a0a0a0"
    };
    public static Role CreateOwner(string serverId) => new()
    {
        Name = OwnerRoleName,
        Permissions = Permission.All,
        ServerId = serverId,
        Priority = 0,
        Color = "#cc0700"
    };
}