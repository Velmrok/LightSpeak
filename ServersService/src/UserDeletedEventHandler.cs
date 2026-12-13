using Common.Dto.Events;
using ServersService.src.services;

namespace ServersService.src;

public class UserDeletedEventHandler(IServersApplicationService serversService)
{
    public async Task Handle(UserDeletedEvent evt)
    {
        await serversService.DeleteUserDataAsync(evt.UserId, CancellationToken.None);
    }
}
