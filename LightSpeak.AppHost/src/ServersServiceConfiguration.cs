namespace LightSpeak.AppHost.src;

public static class ServersServiceConfiguration
{
    public static void ConfigureServersService
    (this IResourceBuilder<ProjectResource> serversService, AppParameters p, AppSettings s,AppResources a)
    {
        serversService
            .WithHttpEndpoint(name: "http")
            .WithHttpEndpoint(name: "grpc")
            .WithReference(a.RabbitMQ)
            .WithReference(a.ServersDatabase)
            .WithReference(a.ProfileService)
            .WithEnvironment("SeedDevData", s.IsDev ? "true" : "false")
            .WithEnvironment("AuthSettings__Authority", p.ClientAuthority)
            .WithEnvironment("AuthSettings__Audience", p.ClientAudience)
            .WithEnvironment("IsTesting", s.IsTesting.ToString())
            .WithEnvironment("ClientUrl", p.ClientUrl)
            .WaitFor(a.PostgresServer)
            .WaitFor(a.ServersDatabase)
            .WaitFor(a.RabbitMQ);
    }
}