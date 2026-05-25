using Microsoft.EntityFrameworkCore;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;
using TransactionsMicroservice.Infrastructure.Persistence;
using TransactionsMicroservice.Infrastructure.Persistence.Repositories;
using TransactionsMicroservice.IntegrationTests.Infrastructure;

namespace TransactionsMicroservice.IntegrationTests.Transactions;

public sealed class TransactionRepositoryTests(PostgresContainerFixture fixture)
    : IntegrationTestBase(fixture)
{
    private async Task<Transaction> SeedTransactionAsync(
        Guid? senderId = null, Guid? receiverId = null, decimal amount = 100m)
    {
        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var uow = new UnitOfWork(ctx);
        var tx = Transaction.Create(
            senderId ?? Guid.NewGuid(),
            receiverId ?? Guid.NewGuid(),
            amount,
            "Seed payment");
        await repo.AddAsync(tx);
        await uow.SaveChangesAsync();
        return tx;
    }

    [Fact]
    public async Task AddAsync_PersistsTransactionWithLedgerEntries()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var tx = Transaction.Create(senderId, receiverId, 250m, "Test transfer");

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var uow = new UnitOfWork(ctx);
        await repo.AddAsync(tx);
        await uow.SaveChangesAsync();

        await using var verifyCtx = CreateDbContext();
        var found = await verifyCtx.Transactions
            .Include(t => t.LedgerEntries)
            .FirstOrDefaultAsync(t => t.Id == tx.Id);

        Assert.NotNull(found);
        Assert.Equal(250m, found.Amount);
        Assert.Equal(TransactionStatus.Completed, found.Status);
        Assert.Equal(2, found.LedgerEntries.Count);
        Assert.Contains(found.LedgerEntries,
            e => e.UserId == senderId && e.EntryType == LedgerEntryType.Debit);
        Assert.Contains(found.LedgerEntries,
            e => e.UserId == receiverId && e.EntryType == LedgerEntryType.Credit);
    }

    [Fact]
    public async Task GetByIdWithEntriesAsync_WhenExists_ReturnsWithLedgerEntries()
    {
        var seeded = await SeedTransactionAsync();

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var found = await repo.GetByIdWithEntriesAsync(seeded.Id);

        Assert.NotNull(found);
        Assert.Equal(seeded.Id, found.Id);
        Assert.Equal(2, found.LedgerEntries.Count);
    }

    [Fact]
    public async Task GetByIdWithEntriesAsync_WhenNotExists_ReturnsNull()
    {
        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var found = await repo.GetByIdWithEntriesAsync(Guid.NewGuid());

        Assert.Null(found);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsBothSentAndReceived()
    {
        var userId = Guid.NewGuid();
        await SeedTransactionAsync(senderId: userId, amount: 100m);
        await SeedTransactionAsync(receiverId: userId, amount: 200m);
        await SeedTransactionAsync(); // unrelated

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var paged = await repo.GetByUserIdAsync(userId, 1, 10);

        Assert.Equal(2, paged.TotalCount);
        Assert.Equal(2, paged.Items.Count);
    }

    [Fact]
    public async Task GetByUserIdAsync_Pagination_WorksCorrectly()
    {
        var userId = Guid.NewGuid();
        for (var i = 0; i < 5; i++)
            await SeedTransactionAsync(senderId: userId);

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var paged = await repo.GetByUserIdAsync(userId, pageNumber: 1, pageSize: 3);

        Assert.Equal(5, paged.TotalCount);
        Assert.Equal(3, paged.Items.Count);
        Assert.Equal(2, paged.TotalPages);
        Assert.True(paged.HasNextPage);
        Assert.False(paged.HasPreviousPage);
    }

    [Fact]
    public async Task GetByUserIdAsync_WhenNoTransactions_ReturnsEmpty()
    {
        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var paged = await repo.GetByUserIdAsync(Guid.NewGuid(), 1, 10);

        Assert.Equal(0, paged.TotalCount);
        Assert.Empty(paged.Items);
    }
}
