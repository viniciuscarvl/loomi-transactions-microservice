using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.UnitTests.Domain;

public sealed class TransactionTests
{
    [Fact]
    public void Create_GeneratesCorrectLedgerEntries()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();

        var tx = Transaction.Create(senderId, receiverId, 100m, "Payment");

        Assert.NotEqual(Guid.Empty, tx.Id);
        Assert.Equal(senderId, tx.SenderUserId);
        Assert.Equal(receiverId, tx.ReceiverUserId);
        Assert.Equal(100m, tx.Amount);
        Assert.Equal("Payment", tx.Description);
        Assert.Equal(TransactionStatus.Completed, tx.Status);
        Assert.Equal(2, tx.LedgerEntries.Count);
        Assert.Contains(tx.LedgerEntries,
            e => e.UserId == senderId && e.EntryType == LedgerEntryType.Debit && e.Amount == 100m);
        Assert.Contains(tx.LedgerEntries,
            e => e.UserId == receiverId && e.EntryType == LedgerEntryType.Credit && e.Amount == 100m);
    }

    [Fact]
    public void Create_LedgerEntries_ShareSameCreatedAt()
    {
        var tx = Transaction.Create(Guid.NewGuid(), Guid.NewGuid(), 50m, "Split");

        Assert.Equal(tx.CreatedAt, tx.LedgerEntries[0].CreatedAt);
        Assert.Equal(tx.CreatedAt, tx.LedgerEntries[1].CreatedAt);
    }
}
