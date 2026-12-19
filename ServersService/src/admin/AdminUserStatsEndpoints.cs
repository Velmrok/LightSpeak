using System.Net;
using Common.Constants;
using Common.Services;

namespace ServersService.src.admin;

public static class AdminUserStatsEndpoints
{
    public static IEndpointRouteBuilder MapAdminUserStatsEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/admin/users").RequireAuthorization(GlobalRolesPolicy.Admin);

        users.MapGet("/{userId}/stats", GetUserStats);

        return app;
    }

    private static async Task<IResult> GetUserStats(string userId, IAdminUserStatsService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.GetUserStatsAsync(userId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => result.Data!);
    }
}
