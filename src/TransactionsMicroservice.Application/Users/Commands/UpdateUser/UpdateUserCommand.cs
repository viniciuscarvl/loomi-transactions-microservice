using MediatR;
using TransactionsMicroservice.Domain.Common;
using Unit = TransactionsMicroservice.Domain.Common.Unit;

namespace TransactionsMicroservice.Application.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, string Name, string Email) : IRequest<Result<Unit>>;
