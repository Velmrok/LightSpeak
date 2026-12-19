using Common.Dto.Events;
using Microsoft.EntityFrameworkCore;
using ProfileService.src.database;

namespace ProfileService.src;

public class DevSeedProfilesHandler(AppDbContext db)
{
    public async Task Handle(DevSeedUsersCreatedEvent evt, CancellationToken ct)
    {
        var users = evt.Others.Prepend(evt.Main).ToList();
        var ids = users.Select(u => u.Id).ToList();
        var existing = await db.Profiles.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);

        foreach (var user in users)
        {
            if (!existing.TryGetValue(user.Id, out var profile))
            {
                profile = new Profile { Id = user.Id, Username = user.Username, Email = user.Email };
                db.Profiles.Add(profile);
            }

            profile.CreatedAt = user.CreatedAt;
            profile.IsDeleted = user.DeletedAt is not null;
            profile.DeletedAt = user.DeletedAt;
        }

        await db.SaveChangesAsync(ct);
    }
}
