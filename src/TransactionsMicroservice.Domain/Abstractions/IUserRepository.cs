using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Domain.Abstractions;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
}
