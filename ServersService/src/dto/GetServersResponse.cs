namespace ServersService.src.dto;

public record GetServersResponse(
    List<ServerExtendedSummary> Servers,
    int TotalServers
);