using System.IdentityModel.Tokens.Jwt;
using System.Net;
using Common.Constants;
using Common.Services;

namespace ProfileService.src.admin;

public static class AdminUsersEndpoints
{
    public static IEndpointRouteBuilder MapAdminUsersEndpoints(this IEndpointRouteBuilder app)
    {
        var users = app.MapGroup("/admin/users").RequireAuthorization(GlobalRolesPolicy.Admin);

        users.MapGet("/", ListUsers);
        users.MapGet("/all", ListAllUsers);
        users.MapGet("/{userId}", GetUser);
        users.MapPost("/", CreateUser);
        users.MapPatch("/{userId}", UpdateUser);
        users.MapDelete("/{userId}", DeleteUser);

        return app;
    }

    private static async Task<IResult> ListUsers([AsParameters] AdminUsersQuery query, IAdminUsersService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.ListUsersAsync(query, ctx.RequestAborted);
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => result.Data!);
    }
     private static async Task<IResult> ListAllUsers(IAdminUsersService service,HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.ListAllUsersAsync(ctx.RequestAborted);
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => result.Data!);
    }


    private static async Task<IResult> GetUser(string userId, IAdminUsersService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.GetUserAsync(userId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => result.Data!);
    }

    private static async Task<IResult> CreateUser(CreateUserRequest request, IAdminUsersService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.CreateUserAsync(request, ctx.RequestAborted);
        return responseBuilder.BuildResponse(HttpStatusCode.Created, result, () => result.Data!);
    }

    private static async Task<IResult> UpdateUser(string userId, UpdateUserRequest request, IAdminUsersService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.UpdateUserAsync(ActorId(ctx), userId, request, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static async Task<IResult> DeleteUser(string userId, IAdminUsersService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.DeleteUserAsync(ActorId(ctx), userId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static string ActorId(HttpContext ctx) => ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value;
}
