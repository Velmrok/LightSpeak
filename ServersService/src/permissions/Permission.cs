using System.Text.Json.Serialization;

namespace ServersService.src.permissions;

[JsonConverter(typeof(JsonStringEnumConverter))]
[Flags]
public enum Permission : long
{
    None = 0,
    WriteOnChannel = 1L << 0,
    ReadOnChannel = 1L << 1,
    ManageChannels = 1L << 2,
    ManageRoles = 1L << 3,
    KickMembers = 1L << 4,
    BanMembers = 1L << 5,
    UnbanMembers = 1L << 6,
    ManageInvites = 1L << 7,

    UnreachableRolePermission = 1L << 63,
    All = ~0L & ~UnreachableRolePermission
}