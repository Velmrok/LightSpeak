using System.IdentityModel.Tokens.Jwt;
using ServersService.src.dto;
using ServersService.src.services;
using Common.Services;
using System.Net;
using Common.Dto;
using ServersService.src.permissions;
using Common.Errors;
using Common.Constants;


namespace ServersService.src.endpoints;
public static class ServersEndpoints
{
    public static IEndpointRouteBuilder MapServersEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/", CreateServer).RequireAuthorization();
        app.MapGet("/", GetServers).RequireAuthorization();
        app.MapPost("/{serverId}/channels", CreateChannel).RequirePermission(Permission.ManageChannels);
        app.MapPatch("/{serverId}/roles", PatchRole).RequirePermission(Permission.ManageRoles);
        app.MapPost("/{serverId}/roles", CreateRole).RequirePermission(Permission.ManageRoles);
        app.MapGet("/{serverId}/roles", GetRoles).RequireAuthorization();
        app.MapDelete("/{serverId}/roles/{roleId}", DeleteRole).RequirePermission(Permission.ManageRoles);

        app.MapPost("/channels/{channelId}/messages", PostMessage).RequireAuthorization();
        app.MapPost("/channels/dm/{userId}", OpenDmChannel).RequireAuthorization();


        app.MapGet("/{serverId}", GetServerDetails).RequireAuthorization();
        app.MapGet("/channels/{channelId}/messages", GetChannelMessages).RequireAuthorization();

        app.MapPut("/{serverId}/members/{targetUserId}/roles/{roleId}", AssignRole).RequirePermission(Permission.ManageRoles);
        app.MapDelete("/{serverId}/members/{targetUserId}/roles/{roleId}", RemoveRole).RequirePermission(Permission.ManageRoles);

        app.MapPut("/{serverId}/roles/order", UpdateRoleOrder).RequirePermission(Permission.ManageRoles);

        app.MapDelete("/{serverId}/members/{targetUserId}", KickMember).RequirePermission(Permission.KickMembers);
        app.MapPost("/{serverId}/bans/{targetUserId}", BanMember).RequirePermission(Permission.BanMembers);
        app.MapGet("/{serverId}/bans", GetBans).RequireAuthorization();
        app.MapDelete("/{serverId}/bans/{targetUserId}", UnbanMember).RequirePermission(Permission.UnbanMembers);

        app.MapPost("/{serverId}/invites", CreateInvite).RequirePermission(Permission.ManageInvites);
        app.MapGet("/{serverId}/invites", GetInvites).RequirePermission(Permission.ManageInvites);
        app.MapDelete("/{serverId}/invites/{code}", CancelInvite).RequirePermission(Permission.ManageInvites);
        app.MapPost("/join", JoinServer).RequireAuthorization();

        return app;
    }
        private static async Task<IResult> UpdateRoleOrder(string serverId, UpdateRoleOrderRequest request, IRoleService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.UpdateRoleOrderAsync(serverId, userId, request.RoleIds, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result,() => data!);
    }

    private static async Task<IResult> GetServerDetails(string serverId, IServersApplicationService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.GetServerDetailsAsync(serverId, userId, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result,() => data!);

    }
    private static async Task<IResult> GetServers([AsParameters]GetServersRequest request, IServersApplicationService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.GetServersAsync(request, userId, ctx.RequestAborted);
     
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result,() => result.Data!);
    }
    private static async Task<IResult> GetChannelMessages(string channelId, IServersApplicationService service,
     HttpContext ctx,IResponseBuilderService responseBuilder, DateTime? before, string? beforeId, int limit = 30)
    {
        limit = Math.Clamp(limit, 1, 200);
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.GetChannelMessagesAsync(channelId,before,beforeId,limit, userId, ctx.RequestAborted);

        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result,() => data!);
    }
    private static async Task<IResult> CreateServer(CreateServerRequest request, IServersApplicationService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.CreateServerAsync(request, userId, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.Created, result,() => data!);

    }

    private static async Task<IResult> CreateChannel(string serverId, CreateChannelRequest request, IServersApplicationService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.CreateChannelAsync(serverId, request, userId, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.Created, result,() => data!);

    }
    
    private static async Task<IResult> PostMessage(string channelId, PostMessageRequest request, IServersApplicationService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.PostMessageAsync(channelId, request, userId, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.Created, result,() => data!);

    }
    private static async Task<IResult> PatchRole(string serverId, PatchRoleRequest request, IRoleService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.PatchRoleAsync(serverId,userId, request, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result,() => data!);

    }
    private static async Task<IResult> GetRoles(string serverId,  IRoleService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.GetRolesAsync(serverId,userId,  ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result,() => data!);


    }
    private static async Task<IResult> CreateRole(string serverId, CreateRoleRequest request, IRoleService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.CreateRoleAsync(serverId,userId, request, ctx.RequestAborted);
 
        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.Created, result,() => data!);

    }
    private static async Task<IResult> DeleteRole(string serverId, string roleId, IRoleService service,
     HttpContext ctx,IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.DeleteRoleAsync(serverId,userId, roleId, ctx.RequestAborted);

        return responseBuilder.BuildResponse(result);  

    }
    private static async Task<IResult> OpenDmChannel(string userId, IServersApplicationService service,
     HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var currentUserId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.GetOrCreateDmChannelAsync(currentUserId, userId, ctx.RequestAborted);

        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => new OpenDmChannelResponse(data!));
    }

    private static async Task<IResult> AssignRole(string serverId, string targetUserId, string roleId, IRoleService service,
    HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.AssignRoleAsync(serverId, userId, targetUserId, roleId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static async Task<IResult> RemoveRole(string serverId, string targetUserId, string roleId, IRoleService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.RemoveRoleAsync(serverId, userId, targetUserId, roleId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static async Task<IResult> KickMember(string serverId, string targetUserId, IMemberService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.KickMemberAsync(serverId, userId, targetUserId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static async Task<IResult> BanMember(string serverId, string targetUserId, IMemberService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.BanMemberAsync(serverId, userId, targetUserId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static async Task<IResult> GetBans(string serverId, IMemberService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.GetBansAsync(serverId, userId, ctx.RequestAborted);

        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => data!);
    }

    private static async Task<IResult> CreateInvite(string serverId, CreateInviteRequest request, IInviteService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.CreateInviteAsync(serverId, userId, request, ctx.RequestAborted);

        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.Created, result, () => data!);
    }

    private static async Task<IResult> GetInvites(string serverId, IInviteService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.GetInvitesAsync(serverId, ctx.RequestAborted);

        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => data!);
    }

    private static async Task<IResult> CancelInvite(string serverId, string code, IInviteService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.CancelInviteAsync(serverId, code, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }

    private static async Task<IResult> JoinServer(string code, IServersApplicationService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var userId = ctx.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value!;
        var result = await service.JoinServerAsync(code, userId, ctx.RequestAborted);

        var data = result.Data;
        return responseBuilder.BuildResponse(HttpStatusCode.OK, result, () => data!);
    }

    private static async Task<IResult> UnbanMember(string serverId, string targetUserId, IMemberService service,
        HttpContext ctx, IResponseBuilderService responseBuilder)
    {
        var result = await service.UnbanMemberAsync(serverId, targetUserId, ctx.RequestAborted);
        return responseBuilder.BuildResponse(result);
    }


}