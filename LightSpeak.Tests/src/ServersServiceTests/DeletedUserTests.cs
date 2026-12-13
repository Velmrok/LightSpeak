using System.Net.Http.Json;
using Common.Dto;
using Common.Dto.Events;
using LightSpeak.AppHost.src.Constants;
using Microsoft.EntityFrameworkCore;
using ServersService.src;
using ServersService.src.dto;

namespace LightSpeak.Tests.src.ServersServiceTests;

public class DeletedUserTests : TestBase
{
    private static readonly TimeSpan PropagationTimeout = TimeSpan.FromSeconds(30);

    private Task<AppDbContext> CreateDbContext(CancellationToken ct)
        => Fixture.CreateDbContextAsync<AppDbContext>(ResourcesNames.ServersDatabase, ct);

    private async Task<(HttpClient Client, TestUser User, TestUser Deleted, string ChannelId)> CreateDmWithDeletedUserAsync(CancellationToken ct)
    {
        var client = CreateClient();
        var user = await LoginOnFreshTestUserAsync(client, ct);
        var deleted = await CreateUniqueTestUserAsync(ct);

        var json = await client.PostAsJsonAsync($"/api/servers/channels/dm/{deleted.Id}/messages", new PostMessageRequest("Hi"), ct);
        Assert.Equal(HttpStatusCode.Created, json.StatusCode);
        var channelId = (await ReadFromJson<ChannelMessage>(json, ct)).Data!.ChannelId;

        var adminClient = Fixture.CreateGatewayClient(new CookieContainer());
        await LoginOnFreshAdminAsync(adminClient, ct);
        var delete = await adminClient.DeleteAsync($"/api/admin/users/{deleted.Id}", ct);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);

        await Eventually.Assert(async () =>
        {
            await using var db = await CreateDbContext(ct);
            Assert.True(await db.UserSnapshots.AnyAsync(u => u.Id == deleted.Id && u.IsDeleted, ct));
        }, PropagationTimeout, ct);

        return (client, user, deleted, channelId);
    }

    [Fact]
    public async Task PostDmMessage_ToDeletedUser_ReturnsNotFound()
    {
        var ct = CancellationToken.None;
        var (client, _, deleted, _) = await CreateDmWithDeletedUserAsync(ct);

        var json = await client.PostAsJsonAsync($"/api/servers/channels/dm/{deleted.Id}/messages", new PostMessageRequest("Hello?"), ct);

        Assert.Equal(HttpStatusCode.NotFound, json.StatusCode);
    }

    [Fact]
    public async Task PostMessage_InExistingDmWithDeletedUser_ReturnsForbidden()
    {
        var ct = CancellationToken.None;
        var (client, _, _, channelId) = await CreateDmWithDeletedUserAsync(ct);

        var json = await client.PostAsJsonAsync($"/api/servers/channels/{channelId}/messages", new PostMessageRequest("Hello?"), ct);

        Assert.Equal(HttpStatusCode.Forbidden, json.StatusCode);
    }

    [Fact]
    public async Task GetDms_MarksDeletedUser_AndKeepsHistoryReadable()
    {
        var ct = CancellationToken.None;
        var (client, _, deleted, channelId) = await CreateDmWithDeletedUserAsync(ct);

        var dms = await ReadFromJson<GetDmChannelsResponse>(await client.GetAsync("/api/servers/channels/dm", ct), ct);
        var messages = await client.GetAsync($"/api/servers/channels/{channelId}/messages", ct);

        var dm = Assert.Single(dms.Data!.Channels, c => c.Id == channelId);
        Assert.Equal(deleted.Id, dm.User.Id);
        Assert.True(dm.User.IsDeleted);
        Assert.Equal(HttpStatusCode.OK, messages.StatusCode);
    }

    [Fact]
    public async Task UserDataChangedEvent_DoesNotRestoreDeletedUser()
    {
        var ct = CancellationToken.None;
        var (_, user, deleted, _) = await CreateDmWithDeletedUserAsync(ct);

        await RabbitMqTestHelper.PublishEventAsync(Fixture.RabbitMqConnection, UserDataChangedEvent.RoutingKey,
            new UserDataChangedEvent(deleted.Id, "Resurrected", "https://example.com/a.png"), ct);
        await RabbitMqTestHelper.PublishEventAsync(Fixture.RabbitMqConnection, UserDataChangedEvent.RoutingKey,
            new UserDataChangedEvent(user.Id, "Marker", ""), ct);

        await Eventually.Assert(async () =>
        {
            await using var db = await CreateDbContext(ct);
            Assert.True(await db.UserSnapshots.AnyAsync(u => u.Id == user.Id && u.Name == "Marker", ct));
        }, PropagationTimeout, ct);

        await using var check = await CreateDbContext(ct);
        var snapshot = await check.UserSnapshots.AsNoTracking().FirstAsync(u => u.Id == deleted.Id, ct);
        Assert.True(snapshot.IsDeleted);
        Assert.NotEqual("Resurrected", snapshot.Name);
    }
}
