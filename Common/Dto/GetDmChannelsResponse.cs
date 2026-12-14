namespace Common.Dto;

public record GetDmChannelsResponse(
    List<DmChannelSummary> Channels
);
public record DmChannelSummary(
    string Id,
    SenderSnapshot User,
    MessageSummary LastMessage

);
public record MessageSummary(
    string SenderId,
    string Content,
    DateTime Timestamp
);
