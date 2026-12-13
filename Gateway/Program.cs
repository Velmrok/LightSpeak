using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Common.Dto;
using Common.Identity;
using Common.Services;
using Duende.AccessTokenManagement;
using Duende.AccessTokenManagement.OpenIdConnect;
using Gateway.src;
using Gateway.src.Auth;
using Gateway.src.Extensions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.DataProtection;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var redis = ConnectionMultiplexer.Connect(
    builder.Configuration.GetConnectionString("Redis")!); 

builder.Configuration
    .AddJsonFile("reverseproxy.json", optional: false, reloadOnChange: true);

builder.Services.AddStackExchangeRedisCache(o =>
    o.ConnectionMultiplexerFactory = () => Task.FromResult<IConnectionMultiplexer>(redis));

builder.Services.AddDataProtection().PersistKeysToStackExchangeRedis(redis,"DataProtection-Keys");

builder.Services.AddHealthChecks();

builder.Services.AddHttpForwarderWithServiceDiscovery();

builder.Services.AddOpenIdConnectAccessTokenManagement(options =>
{
    options.ChallengeScheme =
        Scheme.Parse(OpenIdConnectDefaults.AuthenticationScheme);
});
builder.Services.AddAuthorization();

builder.Services.AddServiceDiscovery()
    .AddConfigurationServiceEndpointProvider();
    
builder.Services.AddReverseProxyWithConfig(builder.Configuration);
    

builder.Services.AddServices(builder.Configuration);
builder.Services.AddAuth(builder.Configuration);

if (builder.Configuration.GetValue<bool>("SeedDevData"))
{
    builder.Services.AddSingleton<IEventPublisher, RabbitMqClient>();
    builder.Services.AddHostedService<DevSeeder>();
}

var app = builder.Build();

app.MapGet("/api", () => "Hello World!");



app.MapPost("/api/logout", async (HttpContext ctx, IAuthTokenClient tokenClient, CancellationToken ct) =>
{
    var refreshToken = await ctx.GetTokenAsync("refresh_token");
    if (refreshToken is not null)
    {
        await tokenClient.LogoutAsync(refreshToken, ct);
    }

    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.NoContent();
});

app.MapHealthChecks("api/health");


app.MapPost("/api/login", LoginEndpoint.HandleAsync);
app.MapPost("/api/register", RegisterEndpoint.HandleAsync);


app.UseStaticFiles();   
app.MapReverseProxy();



app.UseAuthentication();
app.UseAuthorization();

app.Map("/api/{**catchall}", () => Results.NotFound()); 
app.MapFallbackToFile("index.html");


app.Run();
