using Common.Clients;
using Common.Dto;

namespace ProfileService.src.services;

public interface IProfileApplicationService : ISectionProvider
{
    Task<CallResult<Profile>> GetProfileAsync(string userId, CancellationToken ct);
    Task<CallResult> CreateProfileAsync(Profile profile, CancellationToken ct);
    Task<CallResult<Profile>> UpdateIdentityDataAsync(string userId, string username, string email, CancellationToken ct);
    Task<CallResult> DeleteProfileAsync(string userId, CancellationToken ct);
    Task<CallResult<GetUserSnapshotResponse>> GetUserSnapshotAsync(string userId, CancellationToken ct);
}