using System.Net.Http.Headers;
using System.Text.Json;

namespace Gateway.src.Auth;

public sealed class KeycloakTokenClient(HttpClient http, IConfiguration config)
{
    public async Task<KeycloakTokens?> PasswordGrantAsync(
        string username, string password, CancellationToken ct)
    {
        var clientId = config["OpenIDConnectSettings:ClientId"]!;
        var clientSecret = config["OpenIDConnectSettings:ClientSecret"]!;

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "password",
            ["client_id"] = clientId,
            ["client_secret"] = clientSecret,
            ["username"] = username,
            ["password"] = password,
            ["scope"] = "openid email offline_access",
        });

        var resp = await http.PostAsync("protocol/openid-connect/token", form, ct);
        if (!resp.IsSuccessStatusCode) return null;

        return await resp.Content.ReadFromJsonAsync<KeycloakTokens>(cancellationToken: ct);
    }

    public async Task<Dictionary<string, JsonElement>?> UserInfoAsync(
        string accessToken, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "protocol/openid-connect/userinfo");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var resp = await http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode) return null;

        return await resp.Content.ReadFromJsonAsync<Dictionary<string, JsonElement>>(cancellationToken: ct);
    }
    public async Task LogoutAsync(string refreshToken, CancellationToken ct)
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = config["OpenIDConnectSettings:ClientId"]!,
            ["client_secret"] = config["OpenIDConnectSettings:ClientSecret"]!,
            ["refresh_token"] = refreshToken,
        });

        await http.PostAsync("protocol/openid-connect/logout", form, ct);
    }
}

