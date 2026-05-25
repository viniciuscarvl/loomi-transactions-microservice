namespace TransactionsMicroservice.Application.Common.DTOs;

public record TransferDetailsDto(
    Guid Id,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<LedgerEntryDto> LedgerEntries);
