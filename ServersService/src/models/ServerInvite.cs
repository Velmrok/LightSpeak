namespace ServersService.src.models;

public class ServerInvite
{
    public required string Code { get; set; }
    public required string ServerId { get; set; }
    public Server Server { get; set; } = null!;
    public required string CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public required DateTime ExpiresAt { get; set; }
}
