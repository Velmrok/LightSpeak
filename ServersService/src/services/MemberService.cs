using Common.Constants;
using Common.Dto;
using Common.Dto.Events;
using Common.Errors;
using Common.Services;
using Microsoft.EntityFrameworkCore;
using ServersService.src.models;
using ServersService.src.permissions;

namespace ServersService.src.services;

public class MemberService(AppDbContext db, IEventPublisher eventPublisher) : IMemberService
{
    private const string section = ResourcesSectionNames.Servers;

    public async Task<CallResult> KickMemberAsync(string serverId, string userId, string targetUserId, CancellationToken ct)
    {
        var prepared = await PrepareModerationAsync(serverId, userId, targetUserId, ct);
        if (!prepared.IsSuccess) return prepared.AsFailure();

        db.Members.Remove(prepared.Data);
        await db.SaveChangesAsync(ct);
        await eventPublisher.PublishEventAsync(new UserLeftServerEvent(targetUserId, serverId), ct);
        return CallResult.Success(section);
    }

    public async Task<CallResult> BanMemberAsync(string serverId, string userId, string targetUserId, CancellationToken ct)
    {
        var prepared = await PrepareModerationAsync(serverId, userId, targetUserId, ct);
        if (!prepared.IsSuccess) return prepared.AsFailure();

        db.Members.Remove(prepared.Data);
        var alreadyBanned = await db.ServerBans.AnyAsync(b => b.ServerId == serverId && b.UserId == targetUserId, ct);
        if (!alreadyBanned)
        {
            db.ServerBans.Add(new ServerBan
            {
                ServerId = serverId,
                UserId = targetUserId,
                BannedById = userId,
            });
        }
        await db.SaveChangesAsync(ct);
        await eventPublisher.PublishEventAsync(new UserLeftServerEvent(targetUserId, serverId), ct);
        return CallResult.Success(section);
    }

    private async Task<CallResult<Member>> PrepareModerationAsync(string serverId, string userId, string targetUserId, CancellationToken ct)
    {
        if (userId == targetUserId)
        {
            var error = new AppError(DomainErrorCode.BusinessRule, "Member.Moderation.Self", "You cannot kick or ban yourself.");
            return CallResult.Fail(section, error);
        }

        var actor = await db.Members
            .Include(m => m.Roles)
            .FirstOrDefaultAsync(m => m.ServerId == serverId && m.UserId == userId, ct);
        var target = await db.Members
            .Include(m => m.Roles)
            .FirstOrDefaultAsync(m => m.ServerId == serverId && m.UserId == targetUserId, ct);

        if (actor is null || target is null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Member.NotFound", "Server or member not found.");
            return CallResult.Fail(section, error);
        }

        if (target.Roles.Any(r => r.Name == DefaultRoles.OwnerRoleName))
        {
            var error = new AppError(DomainErrorCode.BusinessRule, "Member.Moderation.Owner", "The server owner cannot be kicked or banned.");
            return CallResult.Fail(section, error);
        }

        var actorTop = actor.Roles.GetMostPowerfulRole()?.Priority ?? int.MaxValue;
        var targetTop = target.Roles.GetMostPowerfulRole()?.Priority ?? int.MaxValue;
        if (actorTop >= targetTop)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Member.Moderation.Forbidden", "You cannot kick or ban this member.");
            return CallResult.Fail(section, error);
        }

        return CallResult.Success(section, target);
    }
}
