using Microsoft.EntityFrameworkCore;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence.Repositories;

internal sealed class TransactionRepository(ApplicationDbContext context)
    : Repository<Transaction>(context), ITransactionRepository
{
    private readonly ApplicationDbContext _context = context;

    public Task<Transaction?> GetByIdWithEntriesAsync(Guid id, CancellationToken ct = default)
        => _context.Transactions
            .Include(t => t.LedgerEntries)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<PagedList<Transaction>> GetByUserIdAsync(
        Guid userId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Transactions
            .Where(t => t.SenderUserId == userId || t.ReceiverUserId == userId)
            .OrderByDescending(t => t.CreatedAt);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedList<Transaction>(items, pageNumber, pageSize, total);
    }
}
