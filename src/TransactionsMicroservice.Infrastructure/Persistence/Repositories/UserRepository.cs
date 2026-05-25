using Microsoft.EntityFrameworkCore;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(ApplicationDbContext context)
    : Repository<User>(context), IUserRepository
{
    private readonly ApplicationDbContext _context = context;

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => _context.Set<User>()
            .FirstOrDefaultAsync(u => u.Email == email, ct);
}
