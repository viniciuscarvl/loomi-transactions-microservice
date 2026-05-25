using MediatR;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;

public sealed record CreateTransferCommand(
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description) : IRequest<Result<Guid>>;
