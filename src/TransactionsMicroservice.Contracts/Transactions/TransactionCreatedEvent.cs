namespace TransactionsMicroservice.Contracts.Transactions;

public record TransactionCreatedEvent(
    Guid TransactionId,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    DateTimeOffset CreatedAt);
