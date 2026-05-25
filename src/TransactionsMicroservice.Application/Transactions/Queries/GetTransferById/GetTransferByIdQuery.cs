using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;

public sealed record GetTransferByIdQuery(Guid Id) : IRequest<Result<TransferDetailsDto>>;
