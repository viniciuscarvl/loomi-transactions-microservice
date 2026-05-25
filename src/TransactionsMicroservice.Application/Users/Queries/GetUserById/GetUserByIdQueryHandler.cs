using AutoMapper;
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Errors;

namespace TransactionsMicroservice.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler(IUserRepository repository, IMapper mapper)
    : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    public async Task<Result<UserDto>> Handle(GetUserByIdQuery query, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(query.Id, ct);
        if (user is null)
            return UserErrors.NotFound;

        return mapper.Map<UserDto>(user);
    }
}
