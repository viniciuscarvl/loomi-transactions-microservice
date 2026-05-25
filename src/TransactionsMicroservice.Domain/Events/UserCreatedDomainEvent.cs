using TransactionsMicroservice.Domain.Abstractions;

namespace TransactionsMicroservice.Domain.Events;

public record UserCreatedDomainEvent(Guid UserId, string Name, string Email, DateTimeOffset CreatedAt) : IDomainEvent;
