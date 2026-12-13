namespace ProfileService.src.admin;

public record CreateUserRequest(string Username, string Email, string Password, List<string>? Roles);

public record UpdateUserRequest(string? Username, string? Email, string? Password, bool? Enabled, List<string>? Roles);

public record CreateUserResponse(string Id);
