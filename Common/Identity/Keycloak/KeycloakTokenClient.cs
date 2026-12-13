using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace Common.Identity.Keycloak;

public sealed class KeycloakTokenClient(HttpClient http, IOptionsMonitor<KeycloakOptions> optionsMonitor) : IAuthTokenClient
{
    public const string OptionsName = "KeycloakTokenClient";

    private readonly KeycloakOptions _options = optionsMonitor.Get(OptionsName);

    public async Task<AuthTokens?> PasswordGrantAsync(string username, string password, CancellationToken ct)
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["username"] = username,
            ["password"] = password,
            ["scope"] = "openid email offline_access",
        });

        using var resp = await http.PostAsync(Endpoint("protocol/openid-connect/token"), form, ct);
        if (!resp.IsSuccessStatusCode) return null;

        var tokens = await resp.Content.ReadFromJsonAsync<KeycloakTokenResponse>(ct);
        if (tokens is null) return null;

        return new AuthTokens(
            tokens.AccessToken,
            tokens.RefreshToken ?? string.Empty,
            tokens.IdToken ?? string.Empty,
            tokens.TokenType,
            tokens.ExpiresIn);
    }

    public async Task<Dictionary<string, JsonElement>?> UserInfoAsync(string accessToken, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, Endpoint("protocol/openid-connect/userinfo"));
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        using var resp = await http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode) return null;

        return await resp.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>(ct);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken ct)
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
            ["refresh_token"] = refreshToken,
        });

        using var _ = await http.PostAsync(Endpoint("protocol/openid-connect/logout"), form, ct);
    }

    private Uri Endpoint(string path) => new(_options.RealmUri, path);
}
