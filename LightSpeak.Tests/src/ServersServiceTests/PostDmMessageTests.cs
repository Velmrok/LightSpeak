using System.Net.Http.Json;
using Common.Dto;
using LightSpeak.AppHost.src.Constants;
using ServersService.src;
using Microsoft.EntityFrameworkCore;
using Common.Dto.Events;
using System.Text.Json;
using ServersService.src.dto;

namespace LightSpeak.Tests.src.ServersServiceTests;

public class PostDmMessageTests : TestBase
{
    private async Task<AppDbContext> CreateDbContext(CancellationToken ct)
    {
        return await Fixture.CreateDbContextAsync<AppDbContext>(ResourcesNames.ServersDatabase, ct);
    }
    
    [Fact]
    public async Task OpenDmChannel_ReturnsSameChannel_ForBothUsers()
    {
        var ct = CancellationToken.None;
        var client1 = CreateClient();
        var user1 = await LoginOnFreshTestUserAsync(client1, ct);
        var client2 = Fixture.CreateGatewayClient(new CookieContainer());
        var user2 = await LoginOnFreshTestUserAsync(client2, ct);

        var first = await OpenDmChannelAsync(client1, user2.Id, ct);
        var again = await OpenDmChannelAsync(client1, user2.Id, ct);
        var fromOtherSide = await OpenDmChannelAsync(client2, user1.Id, ct);

        Assert.Equal(first, again);
        Assert.Equal(first, fromOtherSide);
    }

    [Fact]
    public async Task OpenDmChannel_WithSelf_ReturnsBadRequest()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        var user = await LoginOnFreshTestUserAsync(client, ct);

        var json = await client.PostAsync($"/api/servers/channels/dm/{user.Id}", null, ct);

        Assert.Equal(HttpStatusCode.BadRequest, json.StatusCode);
    }

    [Fact]
    public async Task PostsDmMessage_Correctly_InOpenedDmChannel()
    {
        var messageContent = "Hello, world!";
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshTestUserAsync(client, ct);
        var user2 = await CreateUniqueTestUserAsync(ct);
        var channelId = await OpenDmChannelAsync(client, user2.Id, ct);

        var data = await PostMessageAsync(client, channelId, messageContent, ct);

        Assert.Equal(messageContent, data.Content);
        Assert.Equal(channelId, data.ChannelId);
        await using var dbContext = await CreateDbContext(ct);
        var messageInDb = await dbContext.ChatMessages.FirstOrDefaultAsync(m => m.Id == data.Id, ct);
        Assert.NotNull(messageInDb);
        Assert.Equal(messageContent, messageInDb.Content);
    }

    [Fact]
    public async Task PostDmMessage_SendsEvent_Correctly_OnSuccessfulPost()
    {
        var messageContent = "Hello, world!";
        var ct = CancellationToken.None;
        var client = CreateClient();
        var user1 = await LoginOnFreshTestUserAsync(client, ct);
        var user2 = await CreateUniqueTestUserAsync(ct);
        var channelId = await OpenDmChannelAsync(client, user2.Id, ct);

        await using var channel = await Fixture.RabbitMqConnection.CreateChannelAsync(cancellationToken: ct);
        var queue = await channel.QueueDeclareAsync(queue: "", durable: false, exclusive: true, autoDelete: true);
        await channel.QueueBindAsync(queue.QueueName, "amq.topic", MessageCreatedEvent.RoutingKey);

        var response = await PostMessageAsync(client, channelId, messageContent, ct);

        await Eventually.Assert(
            async () =>
            {
                var result = await channel.BasicGetAsync(queue.QueueName, autoAck: true);
                Assert.NotNull(result);
                var evt = JsonSerializer.Deserialize<MessageCreatedEvent>(result.Body.Span);
                Assert.NotNull(evt);
                Assert.Equal(messageContent, evt.Content);
                Assert.Equal(response.ChannelId, evt.ChannelId);
                Assert.Contains(user2.Id, evt.RecipientUserIds);
                Assert.Contains(user1.Id, evt.RecipientUserIds);
                Assert.Equal(2, evt.RecipientUserIds.Count);
            }, TimeSpan.FromSeconds(15), ct);
    }

    [Fact]
    public async Task OpenDmChannel_Returns404NotFound_ForNonExistingUser()
    {
        var ct = CancellationToken.None;
        var client = CreateClient();
        await LoginOnFreshTestUserAsync(client, ct);
        var nonExistingUserId = Guid.NewGuid().ToString();

        var json = await client.PostAsync($"/api/servers/channels/dm/{nonExistingUserId}", null, ct);

        Assert.Equal(HttpStatusCode.NotFound, json.StatusCode);
    }
}
