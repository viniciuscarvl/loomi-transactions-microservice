using MediatR;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(string Name, string Email) : IRequest<Result<Guid>>;
