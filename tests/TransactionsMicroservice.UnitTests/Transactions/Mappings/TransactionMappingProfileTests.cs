using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Application.Transactions.Mappings;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.UnitTests.Transactions.Mappings;

public sealed class TransactionMappingProfileTests
{
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<TransactionMappingProfile>(),
        NullLoggerFactory.Instance)
        .CreateMapper();

    [Fact]
    public void Map_Transaction_To_TransferDetailsDto_IncludesLedgerEntries()
    {
        var tx = Transaction.Create(Guid.NewGuid(), Guid.NewGuid(), 100m, "Test");

        var dto = _mapper.Map<TransferDetailsDto>(tx);

        Assert.Equal(tx.Id, dto.Id);
        Assert.Equal(100m, dto.Amount);
        Assert.Equal("Completed", dto.Status);
        Assert.Equal(2, dto.LedgerEntries.Count);
        Assert.Contains(dto.LedgerEntries, e => e.EntryType == "Debit");
        Assert.Contains(dto.LedgerEntries, e => e.EntryType == "Credit");
    }

    [Fact]
    public void Map_Transaction_To_TransferSummaryDto_ExcludesLedgerEntries()
    {
        var tx = Transaction.Create(Guid.NewGuid(), Guid.NewGuid(), 50m, "Summary");

        var dto = _mapper.Map<TransferSummaryDto>(tx);

        Assert.Equal(tx.Id, dto.Id);
        Assert.Equal(50m, dto.Amount);
        Assert.Equal("Completed", dto.Status);
    }
}
