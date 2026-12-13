using Common.Constants;
using Common.Dto;
using Common.Errors;
using Common.Identity;

namespace ProfileService.src.admin;

public interface IAdminUsersService
{
    Task<CallResult<CreateUserResponse>> CreateUserAsync(CreateUserRequest request, CancellationToken ct);
    Task<CallResult> UpdateUserAsync(string actorId, string userId, UpdateUserRequest request, CancellationToken ct);
    Task<CallResult> DeleteUserAsync(string actorId, string userId, CancellationToken ct);
}

public class AdminUsersService(IIdentityAdminClient identity) : IAdminUsersService
{
    private const string Section = ResourcesSectionNames.Profile;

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
        if (IsBlankWhenGiven(request.Username) || IsBlankWhenGiven(request.Email) || IsBlankWhenGiven(request.Password))
            return Fail(DomainErrorCode.Validation, "Admin.User.Update.Invalid", "Username, email and password cannot be empty.");

        var roles = request.Roles?.Distinct().ToList();
        if (roles is not null && FindUnknownRole(roles) is { } unknownRole)
            return UnknownRole(unknownRole);

        var losesOwnAccess = request.Enabled == false || (roles is not null && !roles.Contains(GlobalRoles.Admin));
        if (actorId == userId && losesOwnAccess)
            return Fail(DomainErrorCode.BusinessRule, "Admin.User.Update.Self", "You cannot disable yourself or remove your own admin role.");

        var user = await identity.GetUserAsync(userId, ct);
        if (!user.IsSuccess)
            return user.AsFailure();

        var update = new UpdateIdentityUser(request.Username, request.Email, request.Enabled);
        if (!update.IsEmpty)
        {
            var updated = await identity.UpdateUserAsync(userId, update, ct);
            if (!updated.IsSuccess) return updated;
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

        if (request.Enabled == false)
        {
            var logout = await identity.LogoutUserAsync(userId, ct);
            if (!logout.IsSuccess) return logout;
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

    private static bool IsBlankWhenGiven(string? value) => value is not null && string.IsNullOrWhiteSpace(value);

    private static string? FindUnknownRole(IEnumerable<string> roles) => roles.FirstOrDefault(r => !GlobalRoles.All.Contains(r));

    private static CallFailure UnknownRole(string role) =>
        Fail(DomainErrorCode.Validation, "Admin.User.Role.Unknown", $"Role '{role}' is not a global role.");

    private static CallFailure Fail(DomainErrorCode kind, string code, string details) =>
        CallResult.Fail(Section, new AppError(kind, code, details));
}
