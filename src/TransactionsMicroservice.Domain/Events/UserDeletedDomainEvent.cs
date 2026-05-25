using TransactionsMicroservice.Domain.Abstractions;

namespace TransactionsMicroservice.Domain.Events;

public record UserDeletedDomainEvent(Guid UserId) : IDomainEvent;
