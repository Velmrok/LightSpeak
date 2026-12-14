using Common.Dto;

namespace ServersService.src.dto;

public record ChannelMessage(
    string Id,
    string ChannelId,
    SenderSnapshot Sender,
    string Content,
    DateTime Timestamp
);
