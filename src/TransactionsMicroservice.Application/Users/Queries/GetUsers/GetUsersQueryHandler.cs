using AutoMapper;
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler(IUserRepository repository, IMapper mapper)
    : IRequestHandler<GetUsersQuery, Result<PagedList<UserDto>>>
{
    public async Task<Result<PagedList<UserDto>>> Handle(GetUsersQuery query, CancellationToken ct)
    {
        var paged = await repository.GetPagedAsync(query.PageNumber, query.PageSize, ct);
        var dtos = mapper.Map<List<UserDto>>(paged.Items);
        return new PagedList<UserDto>(dtos, paged.PageNumber, paged.PageSize, paged.TotalCount);
    }
}
