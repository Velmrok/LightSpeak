using Bogus;
using Common.Dto.Events;
using Common.Services;
using Microsoft.EntityFrameworkCore;
using ServersService.src.dto;
using ServersService.src.models;
using ServersService.src.services;
using System.Linq;
namespace ServersService.src;

public class DevSeedHandler(AppDbContext db, IServersApplicationService servers, IEventPublisher events) 
{
    public async Task Handle(DevSeedUsersCreatedEvent evt, CancellationToken ct)
    {
        if (await db.UserSnapshots.AsNoTracking().AnyAsync(u => u.Id == evt.Main.Id, ct)) return; 

        var rnd = new Random(1234);
        var faker = new Faker("pl");
        var all = evt.Others.Prepend(evt.Main).ToList();

        db.UserSnapshots.AddRange(all.Select(u => new UserSnapshot { Id = u.Id, Name = u.Username, AvatarUrl = "" }));

        foreach (var friend in evt.Others.Take(5))
        {
            var (low, high) = ModelsHelper.NormalizePair(evt.Main.Id, friend.Id);
            var channel = new DmChannel { UserLowId = low, UserHighId = high };
            var time = DateTime.UtcNow.AddHours(-rnd.Next(12, 48));

            var count = rnd.Next(10, 30);
            for (var i = 0; i < count; i++)
            {
                time = time.AddMinutes(rnd.Next(1, 30));
                channel.Messages.Add(new ChatMessage
                {
                    SenderId = rnd.Next(2) == 0 ? evt.Main.Id : friend.Id,
                    Content = faker.Lorem.Sentence(),
                    ChannelId = channel.Id,
                    Timestamp = time,
                });
            }
            db.DmChannels.Add(channel);
        }
        await db.SaveChangesAsync(ct);

        var serverNames = new[] { "Programiści", "Gry wieczorem", "Off-topic" };
        var channelNames = new[] { "ogólny", "pomoc", "memy" };

        foreach (var name in serverNames)
        {
            // 1. Serwer, Ty jako właściciel
            var serverResult = await servers.CreateServerAsync(new CreateServerRequest(name), evt.Main.Id, ct);
            if (!serverResult.IsSuccess)
                throw new InvalidOperationException($"Seed: nie udało się utworzyć serwera '{name}'");
            var serverId = serverResult.Data!.ServerId;

            // 2. Rola Everyone, którą CreateServerAsync utworzył dla tego serwera
            var everyoneRole = await db.Roles.FirstAsync(r => r.ServerId == serverId && r.Name == "Everyone", ct);

            // 3. Członkowie: 30 losowych userów
            var members = evt.Others.OrderBy(_ => rnd.Next()).Take(30).ToList();
            foreach (var user in members)
            {
                db.Members.Add(new Member { UserId = user.Id, ServerId = serverId, Roles = [everyoneRole] });
            }
            await db.SaveChangesAsync(ct);

            foreach (var user in members)
            {
                await events.PublishEventAsync(new UserJoinedServerEvent(user.Id, serverId), ct);
            }

            // 4. Kanały i wiadomości w nich
            var authorIds = members.Select(u => u.Id).Append(evt.Main.Id).ToList();
            foreach (var channelName in channelNames)
            {
                var channelResult = await servers.CreateChannelAsync(serverId, new CreateChannelRequest(channelName), evt.Main.Id, ct);
                if (!channelResult.IsSuccess)
                    throw new InvalidOperationException($"Seed: nie udało się utworzyć kanału '{channelName}'");
                var channelId = channelResult.Data!.ChannelId;

                var time = DateTime.UtcNow.AddDays(-rnd.Next(2, 7));
                var count = rnd.Next(10, 40);
                for (var i = 0; i < count; i++)
                {
                    time = time.AddMinutes(rnd.Next(1, 60));
                    db.ChatMessages.Add(new ChatMessage
                    {
                        SenderId = authorIds[rnd.Next(authorIds.Count)],
                        Content = faker.Lorem.Sentence(),
                        ChannelId = channelId,
                        Timestamp = time,
                    });
                }
            }
            await db.SaveChangesAsync(ct);
        }
    }
}