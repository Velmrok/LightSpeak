namespace ServersService.src.dto;

public record GetBansResponse(List<BanDto> Bans);
public record BanDto(string UserId, string Username, string AvatarUrl, string BannedById, DateTime CreatedAt);
