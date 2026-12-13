using System.Text.Json;

namespace Common.Identity;

public interface IAuthTokenClient
{
    Task<AuthTokens?> PasswordGrantAsync(string username, string password, CancellationToken ct);
    Task<Dictionary<string, JsonElement>?> UserInfoAsync(string accessToken, CancellationToken ct);
    Task LogoutAsync(string refreshToken, CancellationToken ct);
}

public sealed record AuthTokens(
    string AccessToken,
    string RefreshToken,
    string IdToken,
    string TokenType,
    int ExpiresIn);
