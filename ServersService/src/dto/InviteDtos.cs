namespace ServersService.src.dto;

public record CreateInviteRequest(int LifetimeMinutes);
public record InviteDto(string Code, string Url, string CreatedById, string CreatedByUsername, DateTime CreatedAt, DateTime ExpiresAt);
public record GetInvitesResponse(List<InviteDto> Invites);
public record JoinServerResponse(string ServerId);
