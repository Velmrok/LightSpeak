using Common.Dto;

namespace Common.Identity;

public interface IIdentityAdminClient
{
    Task<CallResult<string>> CreateUserAsync(CreateIdentityUser user, CancellationToken ct);
    Task<CallResult<IdentityUser>> GetUserAsync(string userId, CancellationToken ct);
    Task<CallResult> UpdateUserAsync(string userId, UpdateIdentityUser update, CancellationToken ct);
    Task<CallResult> SetPasswordAsync(string userId, string password, CancellationToken ct);
    Task<CallResult> DeleteUserAsync(string userId, CancellationToken ct);
    Task<CallResult> LogoutUserAsync(string userId, CancellationToken ct);

    Task<CallResult<IReadOnlyList<string>>> GetGlobalRolesAsync(string userId, CancellationToken ct);
    Task<CallResult> AddGlobalRolesAsync(string userId, IReadOnlyCollection<string> roles, CancellationToken ct);
    Task<CallResult> RemoveGlobalRolesAsync(string userId, IReadOnlyCollection<string> roles, CancellationToken ct);
}

public record CreateIdentityUser(string Username, string Email, string Password);

public record UpdateIdentityUser(string? Username = null, string? Email = null, bool? Enabled = null)
{
    public bool IsEmpty => Username is null && Email is null && Enabled is null;
}

public record IdentityUser(string Id, string Username, string Email, bool Enabled);
