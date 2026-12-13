namespace Common.Dto;

public record UserSummary(
    string Id,
    string Username,
    string AvatarUrl,
    bool IsDeleted = false,
    List<string>? RoleIds = null
);