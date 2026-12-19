using Bogus;
using Common.Dto.Events;
using Common.Errors;
using Common.Identity;
using Common.Services;
public sealed class DevSeeder(IServiceProvider sp,IHostApplicationLifetime lifetime) : BackgroundService
{
    private const int DeletedUsersCount = 15;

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
        var now = DateTime.UtcNow;
        DateTime RandomCreatedAt() => faker.Date.Between(now.AddYears(-2), now.AddDays(-40)).ToUniversalTime();

        var others = new List<SeededUser>();
        for (var i = 1; i <= 200; i++)
        {
            var username = $"{faker.Internet.UserName()}{i}".ToLowerInvariant();
            var email = $"{username}@seed.local";
            var created = await admin.CreateUserAsync(new CreateIdentityUser(username, email, "seed123"), ct);
            if (created.IsSuccess) others.Add(new SeededUser(created.Data, username, email, RandomCreatedAt()));
        }

        for (var i = 0; i < DeletedUsersCount; i++)
        {
            var index = faker.Random.Int(0, others.Count - 1);
            var user = others[index];
            if (user.DeletedAt is not null) continue;

            var deleted = await admin.DeleteUserAsync(user.Id, ct);
            if (!deleted.IsSuccess) throw new InvalidOperationException($"Seed user deletion failed: {deleted.Error!.Details}");
            others[index] = user with { DeletedAt = faker.Date.Between(now.AddDays(-10), now.AddDays(-1)).ToUniversalTime() };
        }

        others.Add(new SeededUser(main2Id, "dev2", "d2@d.d", RandomCreatedAt()));

        await events.PublishEventAsync(new DevSeedUsersCreatedEvent(new SeededUser(mainId, "dev", "d@d.d", RandomCreatedAt()), others), ct);
    }
    private Task WaitForAppStartedAsync(CancellationToken ct)
    {
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        lifetime.ApplicationStarted.Register(() => tcs.TrySetResult());
        ct.Register(() => tcs.TrySetCanceled(ct));
        return tcs.Task;
    }
}