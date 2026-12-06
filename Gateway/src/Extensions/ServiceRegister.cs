
using Gateway.src.Auth;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Gateway.src.Extensions;

public static class ServiceRegister
{
    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddSingleton<ITicketStore, SessionStore>();
        services.AddHttpClient<KeycloakTokenClient>((sp, http) =>
       {
           var authority = configuration["OpenIDConnectSettings:Authority"]
               ?? throw new InvalidOperationException("OpenIDConnectSettings:Authority not set");
           http.BaseAddress = new Uri(authority.TrimEnd('/') + "/");
       });
        return services;
    }
}