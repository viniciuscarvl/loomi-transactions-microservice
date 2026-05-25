using TransactionsMicroservice.Domain.Abstractions;

namespace TransactionsMicroservice.Domain.Events;

public record UserUpdatedDomainEvent(Guid UserId, string Name, string Email) : IDomainEvent;
