using TransactionsMicroservice.Domain.Abstractions;

namespace TransactionsMicroservice.Domain.Events;

public record TransactionCreatedDomainEvent(
    Guid TransactionId,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    DateTimeOffset CreatedAt) : IDomainEvent;
