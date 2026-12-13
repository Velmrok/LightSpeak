using Common.Dto;
using Common.Dto.Events;
using Common.Services;
using ProfileService.src.services;

namespace ProfileService.src;

public class DeleteUserByAdminEventHandler(IProfileApplicationService profileService, IEventPublisher events)
{
    public async Task Handle(KeycloakAdminDeleteUserEvent evt)
    {
        if (evt.UserId is not { } userId)
            return;

        await profileService.DeleteProfileAsync(userId, CancellationToken.None);
        await events.PublishEventAsync(new UserDeletedEvent(userId));
    }
}
