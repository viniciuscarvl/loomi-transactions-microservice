using MediatR;
using TransactionsMicroservice.Domain.Common;
using Unit = TransactionsMicroservice.Domain.Common.Unit;

namespace TransactionsMicroservice.Application.Users.Commands.DeleteUser;

public sealed record DeleteUserCommand(Guid Id) : IRequest<Result<Unit>>;
