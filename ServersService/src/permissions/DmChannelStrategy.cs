using Microsoft.EntityFrameworkCore;
using ServersService.src.models;

namespace ServersService.src.permissions;
public class DmChannelStrategy(AppDbContext db) : IChannelStrategy
{
    public Type ChannelType => typeof(DmChannel);

    public async Task<bool> IsMemberAsync(string userId, Channel channel, CancellationToken ct)
    {
        var dm = (DmChannel)channel;
        return userId == dm.UserLowId || userId == dm.UserHighId;
    }

    public async Task<bool> CanWriteAsync(string userId, Channel channel, CancellationToken ct)
    {
        if (!await IsMemberAsync(userId, channel, ct))
            return false;

        var dm = (DmChannel)channel;
        var otherUserId = userId == dm.UserLowId ? dm.UserHighId : dm.UserLowId;
        return !await db.UserSnapshots.AnyAsync(u => u.Id == otherUserId && u.IsDeleted, ct);
    }

    public async Task<IReadOnlyList<string>> GetRecipientsAsync(Channel channel, CancellationToken ct)
    {
        var dm = (DmChannel)channel;
        return [dm.UserLowId, dm.UserHighId];
    }

    public async Task<bool> CanReadAsync(string userId, Channel channel, CancellationToken ct)
    {
        return await IsMemberAsync(userId, channel, ct);
    }
}

