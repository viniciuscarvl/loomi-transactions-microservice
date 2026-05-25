using AutoMapper;
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;

public sealed class GetTransfersByUserQueryHandler(ITransactionRepository repository, IMapper mapper)
    : IRequestHandler<GetTransfersByUserQuery, Result<PagedList<TransferSummaryDto>>>
{
    public async Task<Result<PagedList<TransferSummaryDto>>> Handle(
        GetTransfersByUserQuery query, CancellationToken ct)
    {
        var paged = await repository.GetByUserIdAsync(
            query.UserId, query.PageNumber, query.PageSize, ct);
        var dtos = mapper.Map<List<TransferSummaryDto>>(paged.Items);
        return new PagedList<TransferSummaryDto>(dtos, paged.PageNumber, paged.PageSize, paged.TotalCount);
    }
}
