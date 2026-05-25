namespace TransactionsMicroservice.Application.Common.DTOs;

public record TransferSummaryDto(
    Guid Id,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    string Status,
    DateTimeOffset CreatedAt);
