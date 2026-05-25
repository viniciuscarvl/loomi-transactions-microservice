namespace TransactionsMicroservice.Application.Common.DTOs;

public record LedgerEntryDto(
    Guid Id,
    Guid UserId,
    string EntryType,
    decimal Amount,
    DateTimeOffset CreatedAt);
