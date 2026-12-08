using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Gateway.src.Auth;

public static class RegisterEndpoint
{
    public sealed record RegisterRequest(string Username, string Email, string Password);

    public static async Task<IResult> HandleAsync(
        RegisterRequest req,
        KeycloakAdminClient admin,
        KeycloakTokenClient token,
        HttpContext ctx,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Username) ||
            string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Password))
            return Results.BadRequest();

        var (created, status,_) = await admin.CreateUserAsync(req.Username, req.Email, req.Password, ct);

        if (!created)
            return status == 409 ? Results.Conflict() : Results.Problem(statusCode: 502);

        var tokens = await token.PasswordGrantAsync(req.Username, req.Password, ct);
        if (tokens is null) return Results.Created("/api/login", null);

        var userInfo = await token.UserInfoAsync(tokens.AccessToken, ct);
        if (userInfo is null) return Results.Created("/api/login", null);

        var principal = LoginEndpoint.BuildPrincipal(userInfo);
        var props = LoginEndpoint.BuildProperties(tokens);
        await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

        return Results.Created("/api/profile/me", null);
    }
}