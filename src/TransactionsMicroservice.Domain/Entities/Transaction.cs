using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.Domain.Entities;

public sealed class Transaction
{
    private Transaction() { }
    private List<LedgerEntry> _ledgerEntries = new();

    public Guid Id { get; private set; }
    public Guid SenderUserId { get; private set; }
    public Guid ReceiverUserId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public TransactionStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyList<LedgerEntry> LedgerEntries => _ledgerEntries.AsReadOnly();

    public static Transaction Create(
        Guid senderUserId,
        Guid receiverUserId,
        decimal amount,
        string description)
    {
        var now = DateTimeOffset.UtcNow;
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            SenderUserId = senderUserId,
            ReceiverUserId = receiverUserId,
            Amount = amount,
            Description = description,
            Status = TransactionStatus.Completed,
            CreatedAt = now
        };
        transaction._ledgerEntries.Add(
            LedgerEntry.Create(transaction.Id, senderUserId, LedgerEntryType.Debit, amount, now));
        transaction._ledgerEntries.Add(
            LedgerEntry.Create(transaction.Id, receiverUserId, LedgerEntryType.Credit, amount, now));
        return transaction;
    }
}
