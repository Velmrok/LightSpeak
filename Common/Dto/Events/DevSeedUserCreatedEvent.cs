namespace Common.Dto.Events;

public record SeededUser(string Id, string Username, string Email, DateTime CreatedAt, DateTime? DeletedAt = null);

public record DevSeedUsersCreatedEvent(SeededUser Main, IReadOnlyList<SeededUser> Others) : IEvent
{
    public static string RoutingKey => "dev.seed.users-created";
}