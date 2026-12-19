using ServersService.src.admin;

namespace LightSpeak.Tests.src.ServersServiceTests;

public class AdminUserStatsTests : TestBase
{
    [Fact]
    public async Task NonAdmin_CannotGetUserStats()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        var user = await LoginOnFreshTestUserAsync(client, ct);

        var json = await client.GetAsync($"/api/servers/admin/users/{user.Id}/stats", ct);

        Assert.Equal(HttpStatusCode.Forbidden, json.StatusCode);
    }

    [Fact]
    public async Task Admin_GetsUserStats_WithServersAndMessageCounts()
    {
        var ct = CancellationToken.None;
        var userClient = CreateClient();
        var user = await LoginOnFreshTestUserAsync(userClient, ct);
        var other = await CreateUniqueTestUserAsync(ct);

        var server = await CreateServerAsync(userClient, "stats-server", ct);
        var channel = await CreateChannelAsync(userClient, server.ServerId, "stats-channel", ct);
        await PostMessageAsync(userClient, channel.Id, "first", ct);
        await PostMessageAsync(userClient, channel.Id, "second", ct);
        var dmChannelId = await OpenDmChannelAsync(userClient, other.Id, ct);
        await PostMessageAsync(userClient, dmChannelId, "dm", ct);

        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);
        var json = await adminClient.GetAsync($"/api/servers/admin/users/{user.Id}/stats", ct);

        Assert.Equal(HttpStatusCode.OK, json.StatusCode);
        var stats = (await ReadFromJson<AdminUserStatsResponse>(json, ct)).Data;
        Assert.NotNull(stats);
        Assert.Equal(1, stats.ServerCount);
        Assert.Equal(1, stats.OwnedServerCount);
        Assert.Equal(1, stats.DmChannelCount);
        Assert.Equal(3, stats.MessageCount);
        Assert.Equal(2, stats.ServerMessageCount);
        Assert.Equal(1, stats.DmMessageCount);
        Assert.NotNull(stats.FirstMessageAt);
        Assert.NotNull(stats.LastMessageAt);
        Assert.True(stats.FirstMessageAt <= stats.LastMessageAt);

        var item = Assert.Single(stats.Servers);
        Assert.Equal(server.ServerId, item.Id);
        Assert.Equal("stats-server", item.Name);
        Assert.True(item.IsOwner);
        Assert.Contains("Owner", item.Roles);
        Assert.Equal(1, item.MemberCount);
        Assert.Equal(2, item.MessageCount);
    }

    [Fact]
    public async Task Admin_GetsEmptyStats_ForUserWithoutActivity()
    {
        var ct = CancellationToken.None;
        var adminClient = CreateClient();
        await LoginOnFreshAdminAsync(adminClient, ct);

        var json = await adminClient.GetAsync($"/api/servers/admin/users/{Guid.NewGuid()}/stats", ct);

        Assert.Equal(HttpStatusCode.OK, json.StatusCode);
        var stats = (await ReadFromJson<AdminUserStatsResponse>(json, ct)).Data;
        Assert.NotNull(stats);
        Assert.Equal(0, stats.ServerCount);
        Assert.Equal(0, stats.MessageCount);
        Assert.Null(stats.LastMessageAt);
        Assert.Empty(stats.Servers);
    }
}
