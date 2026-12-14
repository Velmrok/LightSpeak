namespace ServersService.src.dto;

public record GetServersRequest(
    string? NameFilter,
    int? MinMemberCount,
    int? MaxMemberCount,
    int? Limit,
    int? Page
);