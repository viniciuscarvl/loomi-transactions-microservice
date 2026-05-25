using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery(int PageNumber = 1, int PageSize = 20)
    : IRequest<Result<PagedList<UserDto>>>;
