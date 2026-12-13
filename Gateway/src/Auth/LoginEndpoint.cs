using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Common.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Gateway.src.Auth;

public static class LoginEndpoint
{
    public sealed record LoginRequest(string Username, string Password);

    public static async Task<IResult> HandleAsync(
        LoginRequest req,
        IAuthTokenClient tokenClient,
        HttpContext ctx,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
            return Results.BadRequest();

        var tokens = await tokenClient.PasswordGrantAsync(req.Username, req.Password, ct);
        if (tokens is null) return Results.Unauthorized();

        var userInfo = await tokenClient.UserInfoAsync(tokens.AccessToken, ct);
        if (userInfo is null) return Results.Unauthorized();

        var principal = BuildPrincipal(userInfo);
        var props = BuildProperties(tokens);

        await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

        return Results.Ok();
    }

    public static ClaimsPrincipal BuildPrincipal(Dictionary<string, JsonElement> userInfo)
    {
        var claims = new List<Claim>();

        foreach (var (key, value) in userInfo)
        {
            if (value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in value.EnumerateArray())
                    claims.Add(new Claim(key, item.ToString()));
            }
            else
            {
                claims.Add(new Claim(key, value.ToString()));
            }
        }

        var identity = new ClaimsIdentity(
            claims,
            authenticationType: CookieAuthenticationDefaults.AuthenticationScheme,
            nameType: "preferred_username",
            roleType: "roles");

        return new ClaimsPrincipal(identity);
    }

    public static AuthenticationProperties BuildProperties(AuthTokens tokens)
    {
        var accessExpiresAt = DateTimeOffset.UtcNow.AddSeconds(tokens.ExpiresIn);

        var props = new AuthenticationProperties
        {
            IsPersistent = true,
            IssuedUtc = DateTimeOffset.UtcNow,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7), 
        };

        props.StoreTokens(new[]
        {
            new AuthenticationToken { Name = "access_token",  Value = tokens.AccessToken },
            new AuthenticationToken { Name = "id_token",      Value = tokens.IdToken },
            new AuthenticationToken { Name = "refresh_token", Value = tokens.RefreshToken },
            new AuthenticationToken { Name = "token_type",    Value = tokens.TokenType },
            new AuthenticationToken { Name = "expires_at",    Value = accessExpiresAt.ToString("o") },
        });

        return props;
    }
}