namespace Common.Dto;

public record GetUserServersResponse(
    List<ServerSummary> Servers
);