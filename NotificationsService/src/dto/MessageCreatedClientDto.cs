using Common.Dto;
using Common.Dto.Events;

namespace NotificationsService.src.dto;
public record MessageCreatedClientDto(
    string Id,
    string ChannelId,
    string Content,
    DateTime Timestamp,
    SenderSnapshot Sender);