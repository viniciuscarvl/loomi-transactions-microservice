using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;

public sealed record GetTransfersByUserQuery(
    Guid UserId,
    int PageNumber,
    int PageSize) : IRequest<Result<PagedList<TransferSummaryDto>>>;
