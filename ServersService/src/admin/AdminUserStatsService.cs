using Common.Constants;
using Common.Dto;
using Microsoft.EntityFrameworkCore;
using ServersService.src.models;

namespace ServersService.src.admin;

public interface IAdminUserStatsService
{
    Task<CallResult<AdminUserStatsResponse>> GetUserStatsAsync(string userId, CancellationToken ct);
}

public class AdminUserStatsService(AppDbContext db) : IAdminUserStatsService
{
    private const string Section = ResourcesSectionNames.Servers;

    public async Task<CallResult<AdminUserStatsResponse>> GetUserStatsAsync(string userId, CancellationToken ct)
    {
        var memberships = await db.Members
            .AsNoTracking()
            .Where(m => m.UserId == userId)
            .Select(m => new
            {
                m.Server.Id,
                m.Server.Name,
                m.Server.AvatarUrl,
                MemberCount = m.Server.Members.Count,
                Roles = m.Roles.OrderBy(r => r.Priority).Select(r => r.Name).ToList()
            })
            .ToListAsync(ct);

        var userMessages = db.ChatMessages.AsNoTracking().Where(m => m.SenderId == userId);

        var totals = await userMessages
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                First = (DateTime?)g.Min(m => m.Timestamp),
                Last = (DateTime?)g.Max(m => m.Timestamp)
            })
            .FirstOrDefaultAsync(ct);

        var messagesPerServer = await userMessages
            .Join(db.ServerChannels, m => m.ChannelId, c => c.Id, (m, c) => c.ServerId)
            .GroupBy(serverId => serverId)
            .Select(g => new { ServerId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.ServerId, x => x.Count, ct);

        var dmChannelCount = await db.DmChannels
            .AsNoTracking()
            .CountAsync(c => c.UserLowId == userId || c.UserHighId == userId, ct);

        var servers = memberships
            .Select(m => new AdminUserServerItem(
                m.Id,
                m.Name,
                m.AvatarUrl,
                m.MemberCount,
                m.Roles.Contains(DefaultRoles.OwnerRoleName),
                m.Roles,
                messagesPerServer.GetValueOrDefault(m.Id)))
            .OrderByDescending(s => s.IsOwner)
            .ThenBy(s => s.Name)
            .ToList();

        var messageCount = totals?.Count ?? 0;
        var serverMessageCount = messagesPerServer.Values.Sum();

        return CallResult.Success(Section, new AdminUserStatsResponse(
            ServerCount: servers.Count,
            OwnedServerCount: servers.Count(s => s.IsOwner),
            DmChannelCount: dmChannelCount,
            MessageCount: messageCount,
            ServerMessageCount: serverMessageCount,
            DmMessageCount: messageCount - serverMessageCount,
            FirstMessageAt: totals?.First,
            LastMessageAt: totals?.Last,
            Servers: servers));
    }
}
