using Bogus;
using Common.Dto.Events;
using Common.Errors;
using Common.Identity;
using Common.Services;
public sealed class DevSeeder(IServiceProvider sp,IHostApplicationLifetime lifetime) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
         await WaitForAppStartedAsync(ct);
         
        using var scope = sp.CreateScope();
        var admin = scope.ServiceProvider.GetRequiredService<IIdentityAdminClient>();
        var events = scope.ServiceProvider.GetRequiredService<IEventPublisher>();

        var mainPassword = "dev";
        var main = await admin.CreateUserAsync(new CreateIdentityUser("dev", "d@d.d", mainPassword), ct);
        var main2 = await admin.CreateUserAsync(new CreateIdentityUser("dev2", "d2@d.d", mainPassword), ct);
        if (main.Error?.StatusCode == DomainErrorCode.Conflict || main2.Error?.StatusCode == DomainErrorCode.Conflict)
        {
            return;
        }
        if (!main.IsSuccess) throw new InvalidOperationException($"Main user creation failed: {main.Error!.Details}");
        if (!main2.IsSuccess) throw new InvalidOperationException($"Main user creation failed: {main2.Error!.Details}");
        var mainId = main.Data;
        var main2Id = main2.Data;

        var adminRole = await admin.AddGlobalRolesAsync(mainId, [GlobalRoles.Admin], ct);
        if (!adminRole.IsSuccess) throw new InvalidOperationException($"Assigning admin role to main user failed: {adminRole.Error!.Details}");


        Randomizer.Seed = new Random(1234);
        var faker = new Faker("pl");
        var others = new List<SeededUser>();
        for (var i = 1; i <= 200; i++)
        {
            var username = $"{faker.Internet.UserName()}{i}".ToLowerInvariant();
            var created = await admin.CreateUserAsync(new CreateIdentityUser(username, $"{username}@seed.local", "seed123"), ct);
            if (created.IsSuccess) others.Add(new SeededUser(created.Data, username));
        }
        others.Add(new SeededUser(main2Id, "dev2"));

        await events.PublishEventAsync(new DevSeedUsersCreatedEvent(new SeededUser(mainId, "dev"), others), ct);
    }
    private Task WaitForAppStartedAsync(CancellationToken ct)
    {
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lifetime.ApplicationStarted.Register(() => tcs.TrySetResult());
        ct.Register(() => tcs.TrySetCanceled(ct));
        return tcs.Task;
    }
}