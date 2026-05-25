using AutoMapper;
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Errors;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;

public sealed class GetTransferByIdQueryHandler(ITransactionRepository repository, IMapper mapper)
    : IRequestHandler<GetTransferByIdQuery, Result<TransferDetailsDto>>
{
    public async Task<Result<TransferDetailsDto>> Handle(GetTransferByIdQuery query, CancellationToken ct)
    {
        var transaction = await repository.GetByIdWithEntriesAsync(query.Id, ct);
        if (transaction is null)
            return TransactionErrors.NotFound;

        return mapper.Map<TransferDetailsDto>(transaction);
    }
}
