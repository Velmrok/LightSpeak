namespace ProfileService.src.admin;

public record CreateUserRequest(string Username, string Email, string Password, List<string>? Roles);

public record UpdateUserRequest(string? Username, string? Email, string? Password, bool? Enabled, List<string>? Roles);

public record CreateUserResponse(string Id);

public record AdminUsersQuery(
    string? Search,
    string? Status,
    DateTime? CreatedFrom,
    DateTime? CreatedTo,
    string? SortBy,
    string? SortDir,
    int? Page,
    int? PageSize);

public record AdminUserListItem(
    string Id,
    string Username,
    string Email,
    string AvatarUrl,
    DateTime CreatedAt,
    bool IsDeleted,
    DateTime? DeletedAt);

public record AdminUserDetails(
    string Id,
    string Username,
    string Email,
    string AvatarUrl,
    string Language,
    DateTime CreatedAt,
    bool IsDeleted,
    DateTime? DeletedAt,
    bool Enabled,
    IReadOnlyList<string> Roles);

public record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);
