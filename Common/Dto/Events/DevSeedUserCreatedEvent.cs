namespace Common.Dto.Events;

public record SeededUser(string Id, string Username);

public record DevSeedUsersCreatedEvent(SeededUser Main, IReadOnlyList<SeededUser> Others) : IEvent
{
    public static string RoutingKey => "dev.seed.users-created";
}