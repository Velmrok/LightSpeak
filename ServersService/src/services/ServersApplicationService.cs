
using Common.Clients;
using Microsoft.EntityFrameworkCore;
using ServersService.src.dto;
using ServersService.src.models;
using Common.Mappers;
using Common.Dto;
using Common.Constants;
using Common.Errors;
using Common.Services;
using Common.Dto.Events;
using ServersService.src.permissions;

namespace ServersService.src.services;

public class ServersApplicationService(AppDbContext db, IProfileClient profileClient, IEventPublisher eventPublisher,IChannelStrategyResolver channelStrategyResolver) : IServersApplicationService
{ 
    private const string section = ResourcesSectionNames.Servers;

    public async Task<CallResult<CreateChannelResponse>> CreateChannelAsync(string serverId, CreateChannelRequest request, string userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            var error = new AppError(DomainErrorCode.Validation,"InvalidChannelName", "Channel name cannot be empty or whitespace.");
            return CallResult.Fail(section, error);
        }
        
        var server = await db.Servers.FirstOrDefaultAsync(s => s.Id == serverId, cancellationToken);
        var isMember = await db.Set<Member>().AnyAsync(m => m.ServerId == serverId && m.UserId == userId, cancellationToken);

        
        // Even if the server exists, return 404 for unauthorized users to avoid revealing the existence of the server.
        if (server == null || !isMember)
        {
            var error = new AppError(DomainErrorCode.NotFound, "ServerNotFound", $"Server with ID '{serverId}' not found.");
            return CallResult.Fail(section, error);
        }
        var nextPosition = await db.ServerChannels
            .Where(c => c.ServerId == serverId)
            .Select(c => (int?)c.Position)
            .MaxAsync(cancellationToken) ?? -1;

        var channel = new ServerChannel
        {
            Name = request.Name,
            ServerId = server.Id,
            Position = nextPosition + 1
        };

        db.ServerChannels.Add(channel);
        await db.SaveChangesAsync(cancellationToken);

        var response = new CreateChannelResponse
        (
            Name : channel.Name,
            Id : channel.Id
        );
        return CallResult.Success(section, response); 
    }
    public async Task<CallResult<string>> GetOrCreateDmChannelAsync(string userId, string targetUserId, CancellationToken cancellationToken)
    {
        if (userId == targetUserId)
        {
            var error = new AppError(DomainErrorCode.Validation, "InvalidTargetUser", "Cannot create a DM channel with yourself.");
            return CallResult.Fail(section, error);
        }
        var targetSnapshot = await GetUserSnapshot(targetUserId, cancellationToken) ;
        if (!targetSnapshot.IsSuccess) return targetSnapshot.AsFailure();
        
        var (low, high) = ModelsHelper.NormalizePair(userId, targetUserId);
        var existingChannel = await db.DmChannels.Where(ch=>ch.UserLowId==low && ch.UserHighId==high).FirstOrDefaultAsync(cancellationToken);

        if (existingChannel != null)
        {
            
            return CallResult.Success(section, existingChannel.Id);
        }

        var dmChannel = new DmChannel
        {
            UserLowId = low,
            UserHighId = high
        };

        db.DmChannels.Add(dmChannel);
        await db.SaveChangesAsync(cancellationToken);

        return CallResult.Success(section, dmChannel.Id);
    }
    public async Task<CallResult<CreateServerResponse>> CreateServerAsync(CreateServerRequest request,string userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            var error = new AppError(DomainErrorCode.Validation,"InvalidServerName", "Server name cannot be empty or whitespace.");
            return CallResult.Fail(section, error);
        }
        var user = await GetUserSnapshot(userId, cancellationToken);
        if (!user.IsSuccess) 
        {
            return user.AsFailure();
        }
        
        var server = new Server
        {
            Name = request.Name,
        };
        var everyoneRole = DefaultRoles.CreateEveryone(server.Id);
        var ownerRole = DefaultRoles.CreateOwner(server.Id);
        db.Roles.Add(everyoneRole);
        db.Roles.Add(ownerRole);
        var newMember = new Member
        {
            UserId = userId,
            ServerId = server.Id,
            Server = server,
            Roles = [everyoneRole, ownerRole]
        };
        server.Members.Add(newMember);
        server.Roles.Add(everyoneRole);
        server.Roles.Add(ownerRole);
        
        db.Servers.Add(server);
        
        await db.SaveChangesAsync(cancellationToken);
        await eventPublisher.PublishEventAsync(new UserJoinedServerEvent(userId, server.Id), cancellationToken);
        var response = new CreateServerResponse
        (
            Name : server.Name,
            ServerId : server.Id
        );
        return CallResult.Success(section, response);
    }
    public async Task<CallResult<JoinServerResponse>> JoinServerAsync(string code, string userId, CancellationToken cancellationToken)
    {
        var invite = await db.ServerInvites.FirstOrDefaultAsync(i => i.Code == code, cancellationToken);
        if (invite is null || invite.ExpiresAt <= DateTime.UtcNow)
        {
            var error = new AppError(DomainErrorCode.NotFound, "Invite.NotFound", "Invite does not exist or has expired.");
            return CallResult.Fail(section, error);
        }

        var isBanned = await db.ServerBans.AnyAsync(b => b.ServerId == invite.ServerId && b.UserId == userId, cancellationToken);
        if (isBanned)
        {
            var error = new AppError(DomainErrorCode.Forbidden, "Invite.Banned", "You are banned from this server.");
            return CallResult.Fail(section, error);
        }

        var isMember = await db.Members.AnyAsync(m => m.ServerId == invite.ServerId && m.UserId == userId, cancellationToken);
        if (isMember)
        {
            var error = new AppError(DomainErrorCode.Conflict, "Invite.AlreadyMember", "You are already a member of this server.");
            return CallResult.Fail(section, error);
        }

        var user = await GetUserSnapshot(userId, cancellationToken);
        if (!user.IsSuccess) return user.AsFailure();

        var everyoneRole = await db.Roles.FirstAsync(r => r.ServerId == invite.ServerId && r.Name == DefaultRoles.EveryoneRoleName, cancellationToken);
        db.Members.Add(new Member
        {
            UserId = userId,
            ServerId = invite.ServerId,
            Roles = [everyoneRole],
        });
        await db.SaveChangesAsync(cancellationToken);
        await eventPublisher.PublishEventAsync(new UserJoinedServerEvent(userId, invite.ServerId), cancellationToken);

        return CallResult.Success(section, new JoinServerResponse(invite.ServerId));
    }

    private async Task<CallResult<UserSnapshot>> GetUserSnapshot(string userId, CancellationToken cancellationToken)
    {
        var user = await db.UserSnapshots.FirstOrDefaultAsync(m => m.Id == userId, cancellationToken);
        if (user == null)
        {
            var callResult = await profileClient.GetUserSnapshotAsync(userId, cancellationToken);
            if (!callResult.IsSuccess)
            {
                return callResult.AsFailure();
            }
            var userSnapshot = callResult.Data;
            ArgumentNullException.ThrowIfNull(userSnapshot, nameof(userSnapshot));

            user = await db.UserSnapshots.FirstOrDefaultAsync(m => m.Id == userId, cancellationToken);
            if (user != null)
            {
                return CallResult.Success(section, user);
            }

            var newUser = new UserSnapshot
            {
                Id = userSnapshot.UserId,
                Name = userSnapshot.Username,
                AvatarUrl = userSnapshot.AvatarUrl
            };
           
            db.UserSnapshots.Add(newUser);
            return CallResult.Success(section, newUser);
        }
        if (user.IsDeleted)
        {
            var error = new AppError(DomainErrorCode.NotFound, "UserDeleted", $"User with ID '{userId}' has been deleted.");
            return CallResult.Fail(section, error);
        }
        return CallResult.Success(section, user);
    }

    public async Task<CallResult<ChannelMessage>> PostMessageAsync(string channelId, PostMessageRequest request, string userId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
        {
            var error = new AppError(DomainErrorCode.Validation, "InvalidMessageContent", "Message content cannot be empty or whitespace.");
            return CallResult.Fail(section, error);
        }

        var channel = await db.Channels.FirstOrDefaultAsync(c => c.Id == channelId, cancellationToken);


        var strategy = channel is null ? null : channelStrategyResolver.For(channel);

        if (channel is null || strategy is null || !await strategy.IsMemberAsync(userId, channel, cancellationToken))
        {
            var error = new AppError(DomainErrorCode.NotFound, "ChannelNotFound", $"Channel with ID '{channelId}' not found.");
            return new(section, null, error);
        }

        if (!await strategy.CanWriteAsync(userId, channel, cancellationToken))
        {
            var error = new AppError(DomainErrorCode.Forbidden, "PermissionDenied", $"User '{userId}' does not have permission to write in channel '{channelId}'.");
            return new(section, null, error);
        }

        var message = new ChatMessage
        {
            Id = Guid.NewGuid().ToString(),
            SenderId = userId,
            Content = request.Content,
            ChannelId = channel.Id
        };

        db.ChatMessages.Add(message);
       

      
        var senderSnapshotResult = await GetUserSnapshot(userId, cancellationToken);
        if (!senderSnapshotResult.IsSuccess) return senderSnapshotResult.AsFailure();
        var sender = senderSnapshotResult.Data;


        var recipientUserIds= await strategy.GetRecipientsAsync(channel, cancellationToken);

        var senderSnapshot = new SenderSnapshot(sender.Id, sender.Name, sender.AvatarUrl, sender.IsDeleted);

          var response = new ChannelMessage
        (
            Id: message.Id,
            ChannelId: message.ChannelId,
            Sender: senderSnapshot,
            Content: message.Content,
            Timestamp: message.Timestamp
        );
        var messageCreatedEvent = new MessageCreatedEvent(message.Id, message.ChannelId, senderSnapshot, message.Content, recipientUserIds, message.Timestamp);

        
         await db.SaveChangesAsync(cancellationToken);
         await eventPublisher.PublishEventAsync(messageCreatedEvent, cancellationToken);
        return CallResult.Success(section, response);
    }
    public async Task<CallResult> UpdateUserDataAsync(string userId, string username, string avatarUrl, CancellationToken cancellationToken)
    {
        var userSnapshot = await db.UserSnapshots.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (userSnapshot?.IsDeleted == true)
            return CallResult.Success(section);
        if (userSnapshot == null)
        {
            userSnapshot = new UserSnapshot
            {
                Id = userId,
                Name = username,
                AvatarUrl = avatarUrl
            };
            db.UserSnapshots.Add(userSnapshot);
        }
        else
        {
            userSnapshot.Name = username;
            userSnapshot.AvatarUrl = avatarUrl;
        }
        await db.SaveChangesAsync(cancellationToken);
        return CallResult.Success(section);
    }

    public async Task<CallResult> DeleteUserDataAsync(string userId, CancellationToken cancellationToken)
    {
        var user = await db.UserSnapshots.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user == null)
            return CallResult.Success(section);

        var memberships = await db.Members
            .Include(m => m.Roles)
            .Where(m => m.UserId == userId)
            .ToListAsync(cancellationToken);

        foreach (var membership in memberships)
        {
            var ownerRole = membership.Roles.FirstOrDefault(r => r.Name == DefaultRoles.OwnerRoleName);
            if (ownerRole != null)
                await TransferOwnershipAsync(membership.ServerId, ownerRole, userId, cancellationToken);
        }

        db.Members.RemoveRange(memberships);
        user.IsDeleted = true;
        user.Name = string.Empty;
        user.AvatarUrl = string.Empty;

        await db.SaveChangesAsync(cancellationToken);
        return CallResult.Success(section);
    }

    private async Task TransferOwnershipAsync(string serverId, Role ownerRole, string leavingUserId, CancellationToken cancellationToken)
    {
        var remaining = await db.Members
            .Include(m => m.Roles)
            .Include(m => m.User)
            .Where(m => m.ServerId == serverId && m.UserId != leavingUserId)
            .ToListAsync(cancellationToken);

        if (remaining.Count == 0)
        {
            var server = await db.Servers.FindAsync([serverId], cancellationToken);
            if (server != null) db.Servers.Remove(server);
            return;
        }

        if (remaining.Any(m => m.Roles.Any(r => r.Id == ownerRole.Id)))
            return;

        var heir = remaining
            .OrderBy(m => m.Roles.Count == 0 ? int.MaxValue : m.Roles.Min(r => r.Priority))
            .ThenBy(m => m.User.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(m => m.UserId, StringComparer.Ordinal)
            .First();

        heir.Roles.Add(ownerRole);
    }

    public async Task<CallResult<GetUserServersResponse>> GetUserServersAsync(string userId, CancellationToken cancellationToken)
    {
       var user = await db.UserSnapshots.Include(u => u.Memberships).ThenInclude(m => m.Server).FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        if (user == null)
        {
            return CallResult.Success(section, new GetUserServersResponse(Servers: []));
        }

        var servers = user.Memberships
            .Select(m => new ServerSummary(m.Server.Id, m.Server.Name, m.Server.AvatarUrl))
            .ToList();

        var response = new GetUserServersResponse
        (
            Servers: servers
        );

        return CallResult.Success(section, response);
    }

    public async Task<CallResult<GetServerDetailsResponse>> GetServerDetailsAsync(string serverId, string userId, CancellationToken cancellationToken)
    {
        var server = db.Servers
            .Include(s => s.Channels.OrderBy(c => c.Position).ThenBy(c => c.Id))
            .Include(s => s.Members)
                .ThenInclude(m => m.User)
            .Include(s => s.Members)
                .ThenInclude(m => m.Roles)
            .Include(s => s.Roles)
            .FirstOrDefault(s => s.Id == serverId);

        if (server == null || !server.Members.Any(m => m.UserId == userId)) 
        {
            var error = new AppError(DomainErrorCode.NotFound, "ServerNotFound", $"Server with ID '{serverId}' not found.");
            return CallResult.Fail(section, error);
        }
        var me = server.Members.First(m => m.UserId == userId);
        var myPermissions = PermissionCalculator.CalculatePermissions(me).ToList();
        var details = new GetServerDetailsResponse(
            Id: server.Id,
            Name: server.Name,
            AvatarUrl: server.AvatarUrl,
            Channels: [.. server.Channels.Select(c => new ChannelSummary(c.Id, c.Name))],
            Members: [.. server.Members.Select(m => new UserSummary(m.User.Id, m.User.Name, m.User.AvatarUrl, m.User.IsDeleted, [.. m.Roles.Select(r => r.Id)]))],
            MyPermissions: myPermissions,
            Roles: [.. server.Roles.OrderBy(r => r.Priority).Select(r => new RoleDto(r.Id, r.Name, r.Priority, r.Color, r.Permissions.ToList()))]
        );
        return CallResult.Success(section, details);
    }

    public async Task<CallResult<GetChannelMessagesResponse>> GetChannelMessagesAsync(string channelId, DateTime? before, string? beforeId, int limit, string userId, CancellationToken cancellationToken)
    {

        var channel = await db.Channels.FirstOrDefaultAsync(c => c.Id == channelId, cancellationToken);
        var strategy = channel is null ? null : channelStrategyResolver.For(channel);
        if (strategy == null || !await strategy.IsMemberAsync(userId, channel!, cancellationToken))
        {
            var error = new AppError(DomainErrorCode.NotFound, "ChannelNotFound", $"Channel with ID '{channelId}' not found.");
            return CallResult.Fail(section, error);
        }
        if (!await strategy.CanReadAsync(userId, channel!, cancellationToken))
        {
            var error = new AppError(DomainErrorCode.Forbidden, "PermissionDenied", $"User '{userId}' does not have permission to read messages in channel '{channelId}'.");
            return CallResult.Fail(section, error);
        }

        var query = db.ChatMessages.AsNoTracking().Where(m => m.ChannelId == channelId);
        if (before is not null)
        {
            var beforeUtc = before.Value.ToUniversalTime();
            query = query.Where(m => m.Timestamp < beforeUtc ||
                (m.Timestamp == beforeUtc && string.Compare(m.Id, beforeId) < 0));
        }

        var page = query
            .OrderByDescending(m => m.Timestamp)
            .ThenByDescending(m => m.Id)
            .Take(limit + 1);

        var messages = await (
                from m in page
                join u in db.UserSnapshots on m.SenderId equals u.Id into users
                from u in users.DefaultIfEmpty()
                orderby m.Timestamp descending, m.Id descending
                select new ChannelMessage(
                    m.Id,
                    m.ChannelId,
                    new SenderSnapshot(
                        m.SenderId,
                        u != null ? u.Name : "",
                        u != null ? u.AvatarUrl : "",
                        u == null || u.IsDeleted),
                    m.Content,
                    m.Timestamp))
            .ToListAsync(cancellationToken);

        var hasMore = messages.Count > limit;
        if (hasMore) messages.RemoveAt(messages.Count - 1);

        messages.Reverse();

        return CallResult.Success(section, new GetChannelMessagesResponse(Messages: messages, HasMore: hasMore));
    }

    public async Task<CallResult<GetDmChannelsResponse>> GetDmChannelsAsync(string userId, CancellationToken cancellationToken)
    {
        var channels = await db.DmChannels
            .AsNoTracking()
            .Where(c => c.UserLowId == userId || c.UserHighId == userId)
            .Where(c => c.Messages.Any())
            .Join(db.UserSnapshots,
                c => c.UserLowId == userId ? c.UserHighId : c.UserLowId,
                u => u.Id,
                (c, u) => new { Channel = c, User = u })
            .Select(x => new
            {
                x.Channel.Id,
                x.User,
                LastAt = x.Channel.Messages.Max(m => (DateTime?)m.Timestamp),
                Last = x.Channel.Messages
                    .OrderByDescending(m => m.Timestamp).ThenByDescending(m => m.Id)
                    .Select(m => new MessageSummary(m.SenderId, m.Content, m.Timestamp))
                    .FirstOrDefault(),
            })
            .OrderByDescending(x => x.LastAt)
            .Select(x => new DmChannelSummary(
                x.Id,
                new SenderSnapshot(x.User.Id, x.User.Name, x.User.AvatarUrl, x.User.IsDeleted),
                x.Last!))
            .ToListAsync(cancellationToken);

        return CallResult.Success(section, new GetDmChannelsResponse(channels));
    }

    public async Task<CallResult<GetServersResponse>> GetServersAsync(GetServersRequest request, string userId, CancellationToken cancellationToken)
    {
        var userSnapshotResult = await GetUserSnapshot(userId, cancellationToken);
        if (!userSnapshotResult.IsSuccess) return userSnapshotResult.AsFailure();
        
        var query = db.Servers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.NameFilter?.Trim()))
        {
            query = query.Where(s => s.Name.ToLower().Contains(request.NameFilter.ToLower()));
        }

        if (request.MinMemberCount.HasValue)
        {
            var min = Math.Max(0, request.MinMemberCount.Value);
            query = query.Where(s => s.Members.Count >= min);
        }

        if (request.MaxMemberCount.HasValue)
        {
            var max = Math.Max(0, request.MaxMemberCount.Value);
            query = query.Where(s => s.Members.Count <= max);
        }

        var totalServers = await query.CountAsync(cancellationToken);

        var limit = Math.Clamp(request.Limit.GetValueOrDefault(10), 1, 100);
        var page = Math.Max(1, request.Page.GetValueOrDefault(1));
        var servers = await query
            .OrderBy(s => s.Name)
            .ThenBy(s => s.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(s => new ServerExtendedSummary(s.Id, s.Name, s.AvatarUrl,s.Description, s.Members.Count))
            .ToListAsync(cancellationToken);

        var response = new GetServersResponse(servers, totalServers);

        return CallResult.Success(section, response);
    }
}
