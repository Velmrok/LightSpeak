namespace Common.Dto.Events;

public record UserDeletedEvent(string UserId) : IEvent
{
    public static string RoutingKey => "user.deleted";
}
