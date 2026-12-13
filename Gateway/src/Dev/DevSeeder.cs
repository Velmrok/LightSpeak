using Bogus;
using Common.Dto.Events;
using Common.Services;
using Gateway.src.Auth;
public sealed class DevSeeder(IServiceProvider sp,IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
         await WaitForAppStartedAsync(ct);
         
        using var scope = sp.CreateScope();
        var admin = scope.ServiceProvider.GetRequiredService<KeycloakAdminClient>();
        var events = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

        var mainPassword = "dev";
        var (created, status, mainId) = await admin.CreateUserAsync("dev", "d@d.d", mainPassword, ct);
        if (status == 409)
        {
            return;
        }
        if (!created || mainId is null) throw new InvalidOperationException($"Main user creation failed: {status}");


        Randomizer.Seed = new Random(1234);
        var faker = new Faker("pl");
        var others = new List<SeededUser>();
        for (var i = 1; i <= 200; i++)
        {
            var username = $"{faker.Internet.UserName()}{i}".ToLowerInvariant();
            var (ok, _, id) = await admin.CreateUserAsync(username, $"{username}@seed.local", "seed123", ct);
            if (ok && id is not null) others.Add(new SeededUser(id, username));
        }
        var main = new SeededUser(mainId, "dev");
        await admin.AssignRealmRoleAsync(mainId, "admin", ct);

        await events.PublishEventAsync(new DevSeedUsersCreatedEvent(main, others), ct);
    }
    private Task WaitForAppStartedAsync(CancellationToken ct)
    {
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lifetime.ApplicationStarted.Register(() => tcs.TrySetResult());
        ct.Register(() => tcs.TrySetCanceled(ct));
        return tcs.Task;
    }
}