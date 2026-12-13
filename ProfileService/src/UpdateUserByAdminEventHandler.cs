using Common.Dto;
using Common.Dto.Events;
using Common.Errors;
using Common.Identity;
using Common.Services;
using ProfileService.src.services;

namespace ProfileService.src;

public class UpdateUserByAdminEventHandler(
    IIdentityAdminClient identity,
    IProfileApplicationService profileService,
    IEventPublisher events)
{
    public async Task Handle(KeycloakAdminUpdateUserEvent evt)
    {
        if (evt.UserId is not { } userId)
            return;

        var user = await identity.GetUserAsync(userId, CancellationToken.None);
        if (user.Error?.StatusCode == DomainErrorCode.NotFound)
            return;
        if (!user.IsSuccess)
            throw new InvalidOperationException($"Could not read user '{userId}' from identity provider: {user.Error!.Details}");

        var profile = await profileService.UpdateIdentityDataAsync(userId, user.Data.Username, user.Data.Email, CancellationToken.None);
        if (!profile.IsSuccess)
            return;

        await events.PublishEventAsync(new UserDataChangedEvent(userId, profile.Data.Username, profile.Data.AvatarUrl));
    }
}
