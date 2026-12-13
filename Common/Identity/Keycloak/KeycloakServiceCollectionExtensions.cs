using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Common.Identity.Keycloak;

public static class KeycloakServiceCollectionExtensions
{
    public static IServiceCollection AddKeycloakAdminClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddKeycloakOptions(KeycloakAdminClient.OptionsName, configuration.GetSection("KeycloakAdmin"));
        services.AddHttpClient<IIdentityAdminClient, KeycloakAdminClient>();
        return services;
    }

    public static IServiceCollection AddKeycloakTokenClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddKeycloakOptions(KeycloakTokenClient.OptionsName, configuration.GetSection("OpenIDConnectSettings"));
        services.AddHttpClient<IAuthTokenClient, KeycloakTokenClient>();
        return services;
    }

    private static void AddKeycloakOptions(this IServiceCollection services, string name, IConfigurationSection section)
    {
        services.AddOptions<KeycloakOptions>(name)
            .Bind(section)
            .Validate(o => o.IsValid, $"Section '{section.Path}' needs a realm Authority (…/realms/<realm>), ClientId and ClientSecret.")
            .ValidateOnStart();
    }
}
