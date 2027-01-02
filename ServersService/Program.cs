using Common;
using Microsoft.EntityFrameworkCore;
using ServersService.src;
using ServersService.src.endpoints;
using Common.Grpc;
using ServersService.src.services;
using Common.Clients;
using Common.Services;
using Microsoft.AspNetCore.Authorization;
using ServersService.src.permissions;
using ServersService.src.grpc;
using ServersService.src.admin;
using Microsoft.AspNetCore.Server.Kestrel.Core;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(endpoint =>
    {
        endpoint.Protocols = HttpProtocols.Http1AndHttp2;
    });
});

builder.Services.AddAuth(builder.Configuration);
builder.Services.AddHealthChecks();

builder.Services.AddServiceDiscovery()
    .AddConfigurationServiceEndpointProvider();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("servers-database")));
builder.AddAndConfigureWolverine();
builder.Services.AddGrpc();

builder.Services.AddAndConfigureProfileServiceClient(builder.Configuration);
    builder.Services.AddSingleton<GrpcCallHandler>();
builder.Services.AddSingleton<IEventPublisher, RabbitMqClient>();

builder.Services.AddSingleton<IResponseBuilderService, ResponseBuilderService>();
builder.Services.AddScoped<IServersApplicationService, ServersApplicationService>();
builder.Services.AddScoped<IProfileClient, ProfileGrpcClient>();
builder.Services.AddScoped<IPermissionService, PermissionService>();
builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>(); 
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IMemberService, MemberService>();
builder.Services.AddScoped<IInviteService, InviteService>();
builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, AuthResultHandler>();
builder.Services.AddScoped<IChannelStrategy, DmChannelStrategy>();
builder.Services.AddScoped<IChannelStrategy, ServerChannelStrategy>();
builder.Services.AddScoped<IChannelStrategyResolver, ChannelStrategyResolver>();
builder.Services.AddScoped<IAdminUserStatsService, AdminUserStatsService>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseAuthentication();
app.UseAuthorization();


if (app.Configuration.GetValue<bool>("IsTesting"))
{
    app.MapGet("/test-unreachable-role-permission", () => Results.Ok()).RequirePermission(Permission.UnreachableRolePermission);
}
   

app.MapServersEndpoints();
app.MapAdminUserStatsEndpoints();
app.MapHealthChecks("/health");

app.MapGrpcService<ServersGrpcService>();

app.Run();

public record ServerResponse(string Id, string Name, List<MemberResponse> Members, List<ChannelResponse> Channels);
public record MemberResponse(string UserId, string Username);
public record ChannelResponse(string Id, string Name);