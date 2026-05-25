using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Domain.Abstractions;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<Transaction?> GetByIdWithEntriesAsync(Guid id, CancellationToken ct = default);
    Task<PagedList<Transaction>> GetByUserIdAsync(
        Guid userId, int pageNumber, int pageSize, CancellationToken ct = default);
}
