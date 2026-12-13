using Common.Errors;
using Common.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Gateway.src.Auth;

public static class RegisterEndpoint
{
    public sealed record RegisterRequest(string Username, string Email, string Password);

    public static async Task<IResult> HandleAsync(
        RegisterRequest req,
        IIdentityAdminClient identityAdmin,
        IAuthTokenClient tokenClient,
        HttpContext ctx,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Username) ||
            string.IsNullOrWhiteSpace(req.Email) ||
            string.IsNullOrWhiteSpace(req.Password))
            return Results.BadRequest();

        var created = await identityAdmin.CreateUserAsync(new CreateIdentityUser(req.Username, req.Email, req.Password), ct);

        if (!created.IsSuccess)
            return created.Error!.StatusCode switch
            {
                DomainErrorCode.Conflict => Results.Conflict(),
                DomainErrorCode.Validation => Results.BadRequest(),
                _ => Results.Problem(statusCode: 502)
            };

        var tokens = await tokenClient.PasswordGrantAsync(req.Username, req.Password, ct);
        if (tokens is null) return Results.Created("/api/login", null);

        var userInfo = await tokenClient.UserInfoAsync(tokens.AccessToken, ct);
        if (userInfo is null) return Results.Created("/api/login", null);

        var principal = LoginEndpoint.BuildPrincipal(userInfo);
        var props = LoginEndpoint.BuildProperties(tokens);
        await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

        return Results.Created("/api/profile/me", null);
    }
}