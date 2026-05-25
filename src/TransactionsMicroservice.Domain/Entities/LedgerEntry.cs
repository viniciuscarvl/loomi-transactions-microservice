using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.Domain.Entities;

public sealed class LedgerEntry
{
    private LedgerEntry() { }

    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public Guid UserId { get; private set; }
    public LedgerEntryType EntryType { get; private set; }
    public decimal Amount { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    internal static LedgerEntry Create(
        Guid transactionId,
        Guid userId,
        LedgerEntryType entryType,
        decimal amount,
        DateTimeOffset createdAt) => new()
    {
        Id = Guid.NewGuid(),
        TransactionId = transactionId,
        UserId = userId,
        EntryType = entryType,
        Amount = amount,
        CreatedAt = createdAt
    };
}
