using Moq;
using TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.UnitTests.Transactions.Commands;

public sealed class CreateTransferCommandHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IEventBus> _eventBusMock = new();
    private readonly CreateTransferCommandHandler _handler;

    public CreateTransferCommandHandlerTests()
    {
        _handler = new CreateTransferCommandHandler(
            _repoMock.Object, _uowMock.Object, _eventBusMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_CreatesTransactionAndReturnsId()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var command = new CreateTransferCommand(senderId, receiverId, 100m, "Payment");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);
        _repoMock.Verify(r =>
            r.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u =>
            u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventBusMock.Verify(e =>
            e.PublishAsync(It.IsAny<TransactionCreatedDomainEvent>(),
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatedTransaction_HasCorrectLedgerEntries()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        Transaction? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Callback<Transaction, CancellationToken>((t, _) => captured = t)
            .Returns(Task.CompletedTask);

        await _handler.Handle(
            new CreateTransferCommand(senderId, receiverId, 250m, "Test"), CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal(2, captured.LedgerEntries.Count);
        Assert.Contains(captured.LedgerEntries,
            e => e.UserId == senderId && e.EntryType == LedgerEntryType.Debit && e.Amount == 250m);
        Assert.Contains(captured.LedgerEntries,
            e => e.UserId == receiverId && e.EntryType == LedgerEntryType.Credit && e.Amount == 250m);
    }
}
