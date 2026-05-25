using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Application.Transactions.Mappings;
using TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Errors;

namespace TransactionsMicroservice.UnitTests.Transactions.Queries;

public sealed class GetTransferByIdQueryHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<TransactionMappingProfile>(),
        NullLoggerFactory.Instance)
        .CreateMapper();
    private readonly GetTransferByIdQueryHandler _handler;

    public GetTransferByIdQueryHandlerTests()
    {
        _handler = new GetTransferByIdQueryHandler(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WhenTransactionExists_ReturnsTransferDetailsDto()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var tx = Transaction.Create(senderId, receiverId, 50m, "Test payment");
        _repoMock
            .Setup(r => r.GetByIdWithEntriesAsync(tx.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tx);

        var result = await _handler.Handle(new GetTransferByIdQuery(tx.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(tx.Id, result.Value.Id);
        Assert.Equal(50m, result.Value.Amount);
        Assert.Equal("Test payment", result.Value.Description);
        Assert.Equal("Completed", result.Value.Status);
        Assert.Equal(2, result.Value.LedgerEntries.Count);
    }

    [Fact]
    public async Task Handle_WhenNotFound_ReturnsNotFoundError()
    {
        _repoMock
            .Setup(r => r.GetByIdWithEntriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        var result = await _handler.Handle(
            new GetTransferByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(TransactionErrors.NotFound.Code, result.Error.Code);
    }
}
