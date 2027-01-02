namespace ServersService.src.models;

public class ServerBan
{
    public required string ServerId { get; set; }
    public Server Server { get; set; } = null!;
    public required string UserId { get; set; }
    public required string BannedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
