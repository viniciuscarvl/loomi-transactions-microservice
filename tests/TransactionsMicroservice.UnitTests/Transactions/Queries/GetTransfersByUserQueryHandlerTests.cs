using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Application.Transactions.Mappings;
using TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.UnitTests.Transactions.Queries;

public sealed class GetTransfersByUserQueryHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<TransactionMappingProfile>(),
        NullLoggerFactory.Instance)
        .CreateMapper();
    private readonly GetTransfersByUserQueryHandler _handler;

    public GetTransfersByUserQueryHandlerTests()
    {
        _handler = new GetTransfersByUserQueryHandler(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ReturnsPagedTransferSummaries()
    {
        var userId = Guid.NewGuid();
        var tx1 = Transaction.Create(userId, Guid.NewGuid(), 100m, "sent");
        var tx2 = Transaction.Create(Guid.NewGuid(), userId, 200m, "received");
        var pagedData = new PagedList<Transaction>([tx1, tx2], 1, 10, 2);

        _repoMock
            .Setup(r => r.GetByUserIdAsync(userId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagedData);

        var result = await _handler.Handle(
            new GetTransfersByUserQuery(userId, 1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal(1, result.Value.PageNumber);
        Assert.Equal(10, result.Value.PageSize);
    }

    [Fact]
    public async Task Handle_EmptyResult_ReturnsEmptyPagedList()
    {
        var userId = Guid.NewGuid();
        var emptyPaged = new PagedList<Transaction>([], 1, 10, 0);
        _repoMock
            .Setup(r => r.GetByUserIdAsync(userId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyPaged);

        var result = await _handler.Handle(
            new GetTransfersByUserQuery(userId, 1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value.TotalCount);
        Assert.Empty(result.Value.Items);
    }
}
