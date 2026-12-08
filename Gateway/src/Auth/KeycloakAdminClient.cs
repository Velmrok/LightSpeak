using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Gateway.src.Auth;

public sealed class KeycloakAdminClient(HttpClient http, IConfiguration config)
{
    private string? adminToken;
    public async Task<(bool created, int status, string? userId)> CreateUserAsync(
        string username, string email, string password, CancellationToken ct)
    {
        var token = await GetAdminTokenAsync(ct);

        using var req = new HttpRequestMessage(HttpMethod.Post, "admin/realms/lightspeak/users")
        {
            Content = JsonContent.Create(new
            {
                username,
                email,
                enabled = true,
                emailVerified = true,
                credentials = new[] { new { type = "password", value = password, temporary = false } },
            }),
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await http.SendAsync(req, ct);
        var userId = resp.Headers.Location?.Segments.Last();
        return (resp.IsSuccessStatusCode, (int)resp.StatusCode, userId);
    }

    private async Task<string> GetAdminTokenAsync(CancellationToken ct)
    {
        if (adminToken is not null) return adminToken;
        var secret = config["KeycloakAdmin:ClientSecret"]
            ?? throw new InvalidOperationException("KeycloakAdmin:ClientSecret not set");

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = "backend-admin",
            ["client_secret"] = secret,
        });

        var resp = await http.PostAsync("realms/lightspeak/protocol/openid-connect/token", form, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(
                $"Keycloak admin token request failed: POST {resp.RequestMessage?.RequestUri} -> {(int)resp.StatusCode}. Body: {error}");
        }

        var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        adminToken = json.GetProperty("access_token").GetString()!;
        return adminToken;
    }
}