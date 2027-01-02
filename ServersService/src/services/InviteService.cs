using System.Security.Cryptography;
using Common.Constants;
using Common.Dto;
using Common.Errors;
using Microsoft.EntityFrameworkCore;
using ServersService.src.dto;
using ServersService.src.models;

namespace ServersService.src.services;

public class InviteService(AppDbContext db, IConfiguration configuration) : IInviteService
{
    private const string section = ResourcesSectionNames.Servers;
    private const int maxLifetimeMinutes = 60 * 24 * 30;
    private const string codeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789";
    private const int codeLength = 8;

    private string BuildJoinUrl(string code) => $"{configuration["ClientUrl"]}/invite?code={code}";

    public async Task<CallResult<InviteDto>> CreateInviteAsync(string serverId, string userId, CreateInviteRequest request, CancellationToken ct)
    {
        if (request.LifetimeMinutes <= 0 || request.LifetimeMinutes > maxLifetimeMinutes)
        {
            var error = new AppError(DomainErrorCode.Validation, "Invite.InvalidLifetime", $"Invite lifetime must be between 1 and {maxLifetimeMinutes} minutes.");
            return CallResult.Fail(section, error);
        }

        var now = DateTime.UtcNow;
        var invite = new ServerInvite
        {
            Code = RandomNumberGenerator.GetString(codeAlphabet, codeLength),
            ServerId = serverId,
            CreatedById = userId,
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(request.LifetimeMinutes),
        };
        db.ServerInvites.Add(invite);
        await db.SaveChangesAsync(ct);

        var creator = await db.UserSnapshots.FirstOrDefaultAsync(u => u.Id == userId, ct);
        var dto = new InviteDto(invite.Code, BuildJoinUrl(invite.Code), userId, creator?.Name ?? "", invite.CreatedAt, invite.ExpiresAt);
        return CallResult.Success(section, dto);
    }

    public async Task<CallResult<GetInvitesResponse>> GetInvitesAsync(string serverId, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var invites = await (
            from i in db.ServerInvites
            where i.ServerId == serverId && i.ExpiresAt > now
            join u in db.UserSnapshots on i.CreatedById equals u.Id into users
            from u in users.DefaultIfEmpty()
            orderby i.CreatedAt descending
            select new { i.Code, i.CreatedById, CreatedByUsername = u != null ? u.Name : "", i.CreatedAt, i.ExpiresAt }
        ).ToListAsync(ct);

        var dtos = invites
            .Select(i => new InviteDto(i.Code, BuildJoinUrl(i.Code), i.CreatedById, i.CreatedByUsername, i.CreatedAt, i.ExpiresAt))
            .ToList();
        return CallResult.Success(section, new GetInvitesResponse(dtos));
    }

    public async Task<CallResult> CancelInviteAsync(string serverId, string code, CancellationToken ct)
    {
        var invite = await db.ServerInvites.FirstOrDefaultAsync(i => i.ServerId == serverId && i.Code == code, ct);
        if (invite is null)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Invite.NotFound", "Invite not found.");
            return CallResult.Fail(section, error);
        }

        db.ServerInvites.Remove(invite);
        await db.SaveChangesAsync(ct);
        return CallResult.Success(section);
    }
}
