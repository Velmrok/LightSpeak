public class Profile
{
    public required string Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Language { get; set; } = "en";
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

    public List<UserServerPosition> ServerPositions { get; set; } = [];
}