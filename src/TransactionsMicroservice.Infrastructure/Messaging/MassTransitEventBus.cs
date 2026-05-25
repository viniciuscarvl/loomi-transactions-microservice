using MassTransit;
using TransactionsMicroservice.Contracts.Transactions;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.Infrastructure.Messaging;

internal sealed class MassTransitEventBus(IPublishEndpoint endpoint) : IEventBus
{
    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class, IDomainEvent
        => message switch
        {
            TransactionCreatedDomainEvent e => endpoint.Publish(
                new TransactionCreatedEvent(
                    e.TransactionId,
                    e.SenderUserId,
                    e.ReceiverUserId,
                    e.Amount,
                    e.Description,
                    e.CreatedAt), ct),
            _ => endpoint.Publish(message, ct)
        };
}
