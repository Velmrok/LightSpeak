using Common.Constants;
using Common.Dto;
using Common.Errors;
using Microsoft.EntityFrameworkCore;
using ProfileService.src.database;

namespace ProfileService.src.services;

public class ProfileApplicationService(AppDbContext appDbContext) : IProfileApplicationService
{
    public string Section => ResourcesSectionNames.Profile;
    public async Task<CallResult> CreateProfileAsync(Profile profile, CancellationToken ct)
    {
        var existingProfile = await appDbContext.Profiles.FindAsync([profile.Id], cancellationToken: ct);
        if (existingProfile != null)
        {
            var error = new AppError(DomainErrorCode.Conflict, "Profile.AlreadyExists", "Profile already exists.");
            return CallResult.Fail(Section,error);
        }

        appDbContext.Profiles.Add(profile);
        await appDbContext.SaveChangesAsync(ct);

        return CallResult.Success(Section);
    }

    public async Task<CallResult<Profile>> UpdateIdentityDataAsync(string userId, string username, string email, CancellationToken ct)
    {
        var profile = await ActiveProfiles().FirstOrDefaultAsync(p => p.Id == userId, ct);
        if (profile == null)
            return NotFound();

        profile.Username = username;
        profile.Email = email;
        await appDbContext.SaveChangesAsync(ct);

        return CallResult.Success(Section, profile);
    }

    public async Task<CallResult> DeleteProfileAsync(string userId, CancellationToken ct)
    {
        var profile = await appDbContext.Profiles.FirstOrDefaultAsync(p => p.Id == userId, ct);
        if (profile == null)
            return NotFound();

        if (!profile.IsDeleted)
        {
            profile.IsDeleted = true;
            profile.DeletedAt = DateTime.UtcNow;
        }

        await appDbContext.UserServerPositions.Where(p => p.UserId == userId).ExecuteDeleteAsync(ct);
        await appDbContext.SaveChangesAsync(ct);
        return CallResult.Success(Section);
    }

    public async Task<CallResult<Profile>> GetProfileAsync(string userId, CancellationToken ct)
    {
        var profile = await ActiveProfiles().FirstOrDefaultAsync(p => p.Id == userId, ct);
        if (profile == null)
            return NotFound();
        return CallResult.Success(Section, profile);
    }

    public async Task<CallResult<GetUserSnapshotResponse>> GetUserSnapshotAsync(string userId, CancellationToken ct)
    {
        var profile = await ActiveProfiles().AsNoTracking().FirstOrDefaultAsync(p => p.Id == userId, ct);
        if (profile == null)
            return NotFound();

        var response = new GetUserSnapshotResponse
        (
            UserId: profile.Id,
            Username: profile.Username,
            AvatarUrl: profile.AvatarUrl
        );
        return CallResult.Success(Section, response);
    }

    private IQueryable<Profile> ActiveProfiles() => appDbContext.Profiles.Where(p => !p.IsDeleted);

    private CallFailure NotFound() =>
        CallResult.Fail(Section, new AppError(DomainErrorCode.NotFound, "Profile.NotFound", "Profile not found."));
}
    
