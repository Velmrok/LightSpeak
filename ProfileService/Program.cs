using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Common;
using Common.Constants;
using Common.Dto;
using Common.Identity;
using Common.Identity.Keycloak;
using Common.Services;
using ImTools;
using JasperFx.Core;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using ProfileService.src;
using ProfileService.src.admin;
using ProfileService.src.database;
using ProfileService.src.grpc;
using ProfileService.src.services;
using Wolverine;
using Wolverine.ErrorHandling;
using Wolverine.RabbitMQ;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options =>
{
    options.ConfigureEndpointDefaults(endpoint =>
    {
        endpoint.Protocols = HttpProtocols.Http1AndHttp2;
    });
});
builder.Services.AddHealthChecks();

builder.AddAndConfigureWolverine();

builder.Services.AddScoped<IResponseBuilderService, ResponseBuilderService>();
builder.Services.AddScoped<IProfileApplicationService, ProfileApplicationService>();
builder.Services.AddScoped<IServersProfileService, ServersProfileService>();
builder.Services.AddScoped<IAdminUsersService, AdminUsersService>();
builder.Services.AddKeycloakAdminClient(builder.Configuration);
builder.Services.AddSingleton<IEventPublisher, RabbitMqClient>();

builder.Services.AddGrpc();
builder.Services.AddAuth(builder.Configuration);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("profile-database")));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.MapHealthChecks("/health");


app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<ProfileGrpcService>();
app.MapAdminUsersEndpoints();






app.MapGet("/me", async (HttpContext ctx, IProfileApplicationService profileService, IResponseBuilderService responseBuilder) =>
{
    var userId = ctx.User.FindFirstValue(JwtRegisteredClaimNames.Sub)!;
    var profileResult = await profileService.GetProfileAsync(userId, CancellationToken.None);
     

    var user = profileResult.Data!;
    return responseBuilder.BuildResponse(System.Net.HttpStatusCode.OK, profileResult,
    () => new GetMeResponse(
            Id: user.Id,
            Username: user.Username,
            AvatarUrl: user.AvatarUrl,
            Email: user.Email ,
            Language: user.Language,
            Roles: [.. ctx.User.FindAll("roles").Select(c => c.Value).Where(GlobalRoles.All.Contains).Distinct()]
        )
    );
}).RequireAuthorization();


app.Run();
