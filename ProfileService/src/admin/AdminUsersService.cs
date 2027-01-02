using Common.Constants;
using Common.Dto;
using Common.Errors;
using Common.Identity;
using Microsoft.EntityFrameworkCore;
using ProfileService.src.database;

namespace ProfileService.src.admin;

public interface IAdminUsersService
{
    Task<CallResult<PagedResponse<AdminUserListItem>>> ListUsersAsync(AdminUsersQuery query, CancellationToken ct);
    Task<CallResult<List<AdminUserListItem>>> ListAllUsersAsync(CancellationToken ct);
    Task<CallResult<AdminUserDetails>> GetUserAsync(string userId, CancellationToken ct);
    Task<CallResult<CreateUserResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken ct);
    Task<CallResult> UpdateUserAsync(string actorId, string userId, UpdateUserRequest request, CancellationToken ct);
    Task<CallResult> DeleteUserAsync(string actorId, string userId, CancellationToken ct);
}

public class AdminUsersService(IIdentityAdminClient identity, AppDbContext db) : IAdminUsersService
{
    private const string Section = ResourcesSectionNames.Profile;
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    public async Task<CallResult<PagedResponse<AdminUserListItem>>> ListUsersAsync(AdminUsersQuery query, CancellationToken ct)
    {
        var page = query.Page ?? 1;
        var pageSize = query.PageSize ?? DefaultPageSize;
        if (page < 1 || pageSize < 1 || pageSize > MaxPageSize)
            return Fail(DomainErrorCode.Validation, "Admin.User.List.Paging", $"Page must be at least 1 and page size between 1 and {MaxPageSize}.");

        if (query.CreatedFrom is { } from && query.CreatedTo is { } to && from > to)
            return Fail(DomainErrorCode.Validation, "Admin.User.List.DateRange", "CreatedFrom cannot be later than CreatedTo.");

        var profiles = db.Profiles.AsNoTracking();

        switch (query.Status?.ToLowerInvariant())
        {
            case null or "" or "active":
                profiles = profiles.Where(p => !p.IsDeleted);
                break;
            case "deleted":
                profiles = profiles.Where(p => p.IsDeleted);
                break;
            case "all":
                break;
            default:
                return Fail(DomainErrorCode.Validation, "Admin.User.List.Status", "Status must be one of: active, deleted, all.");
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{EscapeLike(query.Search.Trim())}%";
            profiles = profiles.Where(p =>
                EF.Functions.ILike(p.Username, pattern, "\\") ||
                EF.Functions.ILike(p.Email, pattern, "\\") ||
                p.Id == query.Search.Trim());
        }

        if (query.CreatedFrom is { } createdFrom)
        {
            var fromUtc = ToUtc(createdFrom);
            profiles = profiles.Where(p => p.CreatedAt >= fromUtc);
        }

        if (query.CreatedTo is { } createdTo)
        {
            var toUtc = ToUtc(createdTo);
            profiles = profiles.Where(p => p.CreatedAt <= toUtc);
        }

        var descending = query.SortDir?.ToLowerInvariant() switch
        {
            null or "" or "asc" => false,
            "desc" => true,
            _ => (bool?)null
        };
        if (descending is null)
            return Fail(DomainErrorCode.Validation, "Admin.User.List.SortDir", "SortDir must be asc or desc.");

        IOrderedQueryable<Profile> ordered;
        switch (query.SortBy?.ToLowerInvariant())
        {
            case null or "" or "createdat":
                ordered = descending.Value ? profiles.OrderByDescending(p => p.CreatedAt) : profiles.OrderBy(p => p.CreatedAt);
                break;
            case "username":
                ordered = descending.Value ? profiles.OrderByDescending(p => p.Username) : profiles.OrderBy(p => p.Username);
                break;
            case "email":
                ordered = descending.Value ? profiles.OrderByDescending(p => p.Email) : profiles.OrderBy(p => p.Email);
                break;
            case "deletedat":
                ordered = descending.Value ? profiles.OrderByDescending(p => p.DeletedAt) : profiles.OrderBy(p => p.DeletedAt);
                break;
            default:
                return Fail(DomainErrorCode.Validation, "Admin.User.List.SortBy", "SortBy must be one of: createdAt, username, email, deletedAt.");
        }

        var total = await profiles.CountAsync(ct);
        var items = await ordered
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new AdminUserListItem(p.Id, p.Username, p.Email, p.AvatarUrl, p.CreatedAt, p.IsDeleted, p.DeletedAt))
            .ToListAsync(ct);

        return CallResult.Success(Section, new PagedResponse<AdminUserListItem>(items, page, pageSize, total));
    }
    public async Task<CallResult<List<AdminUserListItem>>> ListAllUsersAsync(CancellationToken ct)
    {
        var profiles = db.Profiles.AsNoTracking();
        var items = await profiles
            .Select(p => new AdminUserListItem(p.Id, p.Username, p.Email, p.AvatarUrl, p.CreatedAt, p.IsDeleted, p.DeletedAt))
            .ToListAsync(ct);
        return CallResult.Success(Section, items);
    }

    public async Task<CallResult<AdminUserDetails>> GetUserAsync(string userId, CancellationToken ct)
    {
        var profile = await db.Profiles.AsNoTracking().FirstOrDefaultAsync(p => p.Id == userId, ct);
        if (profile is null)
            return Fail(DomainErrorCode.NotFound, "Admin.User.NotFound", "User not found.");

        if (profile.IsDeleted)
            return CallResult.Success(Section, ToDetails(profile, roles: []));

        var roles = await identity.GetGlobalRolesAsync(userId, ct);
        if (!roles.IsSuccess)
            return roles.AsFailure();

        return CallResult.Success(Section, ToDetails(profile, roles.Data));
    }

    public async Task<CallResult<CreateUserResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
            return Fail(DomainErrorCode.Validation, "Admin.User.Create.Invalid", "Username, email and password are required.");

        var roles = request.Roles?.Distinct().ToList() ?? [];
        if (FindUnknownRole(roles) is { } unknownRole)
            return UnknownRole(unknownRole);

        var created = await identity.CreateUserAsync(new CreateIdentityUser(request.Username, request.Email, request.Password), ct);
        if (!created.IsSuccess)
            return created.AsFailure();

        var rolesResult = await identity.AddGlobalRolesAsync(created.Data, roles, ct);
        if (!rolesResult.IsSuccess)
            return rolesResult.AsFailure();

        return CallResult.Success(Section, new CreateUserResponse(created.Data));
    }

    public async Task<CallResult> UpdateUserAsync(string actorId, string userId, UpdateUserRequest request, CancellationToken ct)
    {
        var profile = await db.Profiles.FirstOrDefaultAsync(p => p.Id == userId, ct);
        if (profile is null)
            return Fail(DomainErrorCode.NotFound, "Admin.User.NotFound", "User not found.");
            
        if (IsBlankWhenGiven(request.Username) || IsBlankWhenGiven(request.Email) || IsBlankWhenGiven(request.Password))
            return Fail(DomainErrorCode.Validation, "Admin.User.Update.Invalid", "Username, email and password cannot be empty.");

        var roles = request.Roles?.Distinct().ToList();
        if (roles is not null && FindUnknownRole(roles) is { } unknownRole)
            return UnknownRole(unknownRole);

        if (actorId == userId && roles is not null && !roles.Contains(GlobalRoles.Admin))
            return Fail(DomainErrorCode.BusinessRule, "Admin.User.Update.Self", "You cannot remove your own admin role.");

        var user = await identity.GetUserAsync(userId, ct);
        if (!user.IsSuccess)
            return user.AsFailure();

        var update = new UpdateIdentityUser(request.Username, request.Email);
        if (!update.IsEmpty)
        {
            var updated = await identity.UpdateUserAsync(userId, update, ct);
        
            if (!updated.IsSuccess) return updated;
            if (request.Username is not null) profile.Username = request.Username;
            if (request.Email is not null) profile.Email = request.Email;
            
            await db.SaveChangesAsync(ct);
        }

        if (request.Password is not null)
        {
            var password = await identity.SetPasswordAsync(userId, request.Password, ct);
            if (!password.IsSuccess) return password;
        }

        if (roles is not null)
        {
            var rolesResult = await ReplaceGlobalRolesAsync(userId, roles, ct);
            if (!rolesResult.IsSuccess) return rolesResult;
        }

        return CallResult.Success(Section);
    }

    public async Task<CallResult> DeleteUserAsync(string actorId, string userId, CancellationToken ct)
    {
        if (actorId == userId)
            return Fail(DomainErrorCode.BusinessRule, "Admin.User.Delete.Self", "You cannot delete yourself.");

        return await identity.DeleteUserAsync(userId, ct);
    }

    private async Task<CallResult> ReplaceGlobalRolesAsync(string userId, IReadOnlyCollection<string> roles, CancellationToken ct)
    {
        var current = await identity.GetGlobalRolesAsync(userId, ct);
        if (!current.IsSuccess)
            return current.AsFailure();

        var added = await identity.AddGlobalRolesAsync(userId, [.. roles.Except(current.Data)], ct);
        if (!added.IsSuccess)
            return added;

        return await identity.RemoveGlobalRolesAsync(userId, [.. current.Data.Except(roles)], ct);
    }

    private static AdminUserDetails ToDetails(Profile profile, IReadOnlyList<string> roles) =>
        new(profile.Id, profile.Username, profile.Email, profile.AvatarUrl, profile.Language,
            profile.CreatedAt, profile.IsDeleted, profile.DeletedAt, roles);

    private static string EscapeLike(string value) =>
        value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    private static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    private static bool IsBlankWhenGiven(string? value) => value is not null && string.IsNullOrWhiteSpace(value);

    private static string? FindUnknownRole(IEnumerable<string> roles) => roles.FirstOrDefault(r => !GlobalRoles.All.Contains(r));

    private static CallFailure UnknownRole(string role) =>
        Fail(DomainErrorCode.Validation, "Admin.User.Role.Unknown", $"Role '{role}' is not a global role.");

    private static CallFailure Fail(DomainErrorCode kind, string code, string details) =>
        CallResult.Fail(Section, new AppError(kind, code, details));
}
