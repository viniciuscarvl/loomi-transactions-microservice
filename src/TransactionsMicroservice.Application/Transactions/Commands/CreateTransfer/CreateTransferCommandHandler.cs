using MediatR;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;

public sealed class CreateTransferCommandHandler(
    ITransactionRepository repository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
    : IRequestHandler<CreateTransferCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateTransferCommand command, CancellationToken ct)
    {
        var transaction = Transaction.Create(
            command.SenderUserId,
            command.ReceiverUserId,
            command.Amount,
            command.Description);

        await repository.AddAsync(transaction, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await eventBus.PublishAsync(
            new TransactionCreatedDomainEvent(
                transaction.Id,
                transaction.SenderUserId,
                transaction.ReceiverUserId,
                transaction.Amount,
                transaction.Description,
                transaction.CreatedAt), ct);

        return transaction.Id;
    }
}
