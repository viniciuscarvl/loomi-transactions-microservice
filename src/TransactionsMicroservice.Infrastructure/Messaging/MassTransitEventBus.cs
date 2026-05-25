using MassTransit;
using TransactionsMicroservice.Contracts.Users;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.Infrastructure.Messaging;

internal sealed class MassTransitEventBus(IPublishEndpoint endpoint) : IEventBus
{
    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class, IDomainEvent
        => message switch
        {
            UserCreatedDomainEvent e => endpoint.Publish(
                new UserCreatedEvent(e.UserId, e.Name, e.Email, e.CreatedAt), ct),
            UserUpdatedDomainEvent e => endpoint.Publish(
                new UserUpdatedEvent(e.UserId, e.Name, e.Email), ct),
            UserDeletedDomainEvent e => endpoint.Publish(
                new UserDeletedEvent(e.UserId), ct),
            _ => endpoint.Publish(message, ct)
        };
}
