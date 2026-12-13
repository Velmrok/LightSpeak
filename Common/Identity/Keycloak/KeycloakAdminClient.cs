using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Common.Constants;
using Common.Dto;
using Common.Errors;
using Microsoft.Extensions.Options;

namespace Common.Identity.Keycloak;

public sealed class KeycloakAdminClient(HttpClient http, IOptionsMonitor<KeycloakOptions> optionsMonitor) : IIdentityAdminClient
{
    public const string OptionsName = "KeycloakAdmin";
    private const string Section = ResourcesSectionNames.Identity;
    private static readonly TimeSpan TokenExpirySkew = TimeSpan.FromSeconds(30);
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly KeycloakOptions _options = optionsMonitor.Get(OptionsName);
    private string? _token;
    private DateTimeOffset _tokenExpiresAt;

    public async Task<CallResult<string>> CreateUserAsync(CreateIdentityUser user, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Post, "users", new
        {
            username = user.Username,
            email = user.Email,
            enabled = true,
            emailVerified = true,
            credentials = new[] { new { type = "password", value = user.Password, temporary = false } },
        }, ct);
        if (!resp.IsSuccessStatusCode)
            return await FailAsync(resp, "Identity.User.Create", ct);

        var userId = resp.Headers.Location?.Segments.LastOrDefault();
        if (string.IsNullOrEmpty(userId))
            return CallResult.Fail(Section, new AppError(DomainErrorCode.Internal, "Identity.User.Create",
                "Identity provider did not return the id of the created user."));

        return CallResult.Success(Section, userId);
    }

    public async Task<CallResult<IdentityUser>> GetUserAsync(string userId, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Get, UserPath(userId), null, ct);
        if (!resp.IsSuccessStatusCode)
            return await FailAsync(resp, "Identity.User.Get", ct);

        var user = await resp.Content.ReadFromJsonAsync<KeycloakUser>(JsonOptions, ct);
        return CallResult.Success(Section, new IdentityUser(user!.Id, user.Username, user.Email ?? string.Empty, user.Enabled));
    }

    public async Task<CallResult> UpdateUserAsync(string userId, UpdateIdentityUser update, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Put, UserPath(userId),
            new { username = update.Username, email = update.Email, enabled = update.Enabled }, ct);
        return resp.IsSuccessStatusCode
            ? CallResult.Success(Section)
            : await FailAsync(resp, "Identity.User.Update", ct);
    }

    public async Task<CallResult> SetPasswordAsync(string userId, string password, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Put, $"{UserPath(userId)}/reset-password",
            new { type = "password", value = password, temporary = false }, ct);
        return resp.IsSuccessStatusCode
            ? CallResult.Success(Section)
            : await FailAsync(resp, "Identity.User.Password", ct);
    }

    public async Task<CallResult> DeleteUserAsync(string userId, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Delete, UserPath(userId), null, ct);
        return resp.IsSuccessStatusCode
            ? CallResult.Success(Section)
            : await FailAsync(resp, "Identity.User.Delete", ct);
    }

    public async Task<CallResult> LogoutUserAsync(string userId, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Post, $"{UserPath(userId)}/logout", null, ct);
        return resp.IsSuccessStatusCode
            ? CallResult.Success(Section)
            : await FailAsync(resp, "Identity.User.Logout", ct);
    }

    public async Task<CallResult<IReadOnlyList<string>>> GetGlobalRolesAsync(string userId, CancellationToken ct)
    {
        using var resp = await SendAsync(HttpMethod.Get, $"{UserPath(userId)}/role-mappings/realm", null, ct);
        if (!resp.IsSuccessStatusCode)
            return await FailAsync(resp, "Identity.Roles.Get", ct);

        var roles = await resp.Content.ReadFromJsonAsync<List<KeycloakRole>>(JsonOptions, ct) ?? [];
        IReadOnlyList<string> globalRoles = [.. roles.Select(r => r.Name).Where(GlobalRoles.All.Contains)];
        return CallResult.Success(Section, globalRoles);
    }

    public Task<CallResult> AddGlobalRolesAsync(string userId, IReadOnlyCollection<string> roles, CancellationToken ct)
        => ChangeRoleMappingsAsync(HttpMethod.Post, userId, roles, "Identity.Roles.Add", ct);

    public Task<CallResult> RemoveGlobalRolesAsync(string userId, IReadOnlyCollection<string> roles, CancellationToken ct)
        => ChangeRoleMappingsAsync(HttpMethod.Delete, userId, roles, "Identity.Roles.Remove", ct);

    private async Task<CallResult> ChangeRoleMappingsAsync(
        HttpMethod method, string userId, IReadOnlyCollection<string> roleNames, string errorCode, CancellationToken ct)
    {
        if (roleNames.Count == 0)
            return CallResult.Success(Section);

        var roles = new List<KeycloakRole>(roleNames.Count);
        foreach (var name in roleNames)
        {
            using var roleResp = await SendAsync(HttpMethod.Get, $"roles/{Uri.EscapeDataString(name)}", null, ct);
            if (!roleResp.IsSuccessStatusCode)
                return await FailAsync(roleResp, errorCode, ct);
            roles.Add((await roleResp.Content.ReadFromJsonAsync<KeycloakRole>(JsonOptions, ct))!);
        }

        using var resp = await SendAsync(method, $"{UserPath(userId)}/role-mappings/realm", roles, ct);
        return resp.IsSuccessStatusCode
            ? CallResult.Success(Section)
            : await FailAsync(resp, errorCode, ct);
    }

    private static string UserPath(string userId) => $"users/{Uri.EscapeDataString(userId)}";

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, object? body, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(method, new Uri(_options.AdminRealmUri, path));
        if (body is not null)
            req.Content = JsonContent.Create(body, options: JsonOptions);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await GetTokenAsync(ct));
        return await http.SendAsync(req, ct);
    }

    private async Task<string> GetTokenAsync(CancellationToken ct)
    {
        if (_token is not null && DateTimeOffset.UtcNow < _tokenExpiresAt)
            return _token;

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = "client_credentials",
            ["client_id"] = _options.ClientId,
            ["client_secret"] = _options.ClientSecret,
        });

        using var resp = await http.PostAsync(new Uri(_options.RealmUri, "protocol/openid-connect/token"), form, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var error = await resp.Content.ReadAsStringAsync(ct);
            throw new InvalidOperationException(
                $"Keycloak admin token request failed: POST {resp.RequestMessage?.RequestUri} -> {(int)resp.StatusCode}. Body: {error}");
        }

        var tokens = await resp.Content.ReadFromJsonAsync<KeycloakTokenResponse>(ct);
        _token = tokens!.AccessToken;
        _tokenExpiresAt = DateTimeOffset.UtcNow.AddSeconds(tokens.ExpiresIn) - TokenExpirySkew;
        return _token;
    }

    private static async Task<CallFailure> FailAsync(HttpResponseMessage resp, string code, CancellationToken ct)
    {
        var kind = resp.StatusCode switch
        {
            HttpStatusCode.BadRequest => DomainErrorCode.Validation,
            HttpStatusCode.NotFound => DomainErrorCode.NotFound,
            HttpStatusCode.Conflict => DomainErrorCode.Conflict,
            _ => DomainErrorCode.Unavailable,
        };
        var details = kind == DomainErrorCode.Unavailable
            ? $"Identity provider returned {(int)resp.StatusCode}."
            : await ReadErrorMessageAsync(resp, ct);

        return CallResult.Fail(Section, new AppError(kind, code, details));
    }

    private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage resp, CancellationToken ct)
    {
        var body = await resp.Content.ReadAsStringAsync(ct);
        try
        {
            using var json = JsonDocument.Parse(body);
            if (json.RootElement.TryGetProperty("errorMessage", out var message))
                return message.GetString() ?? body;
            if (json.RootElement.TryGetProperty("error", out var error))
                return error.GetString() ?? body;
        }
        catch (JsonException) { }
        return string.IsNullOrWhiteSpace(body) ? resp.StatusCode.ToString() : body;
    }

    private sealed record KeycloakUser(string Id, string Username, string? Email, bool Enabled);
    private sealed record KeycloakRole(string Id, string Name);
}
