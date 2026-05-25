using MediatR;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Errors;
using TransactionsMicroservice.Domain.Events;
using Unit = TransactionsMicroservice.Domain.Common.Unit;

namespace TransactionsMicroservice.Application.Users.Commands.DeleteUser;

public sealed class DeleteUserCommandHandler(
    IUserRepository repository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
    : IRequestHandler<DeleteUserCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(DeleteUserCommand command, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(command.Id, ct);
        if (user is null)
            return UserErrors.NotFound;

        repository.Delete(user);
        await unitOfWork.SaveChangesAsync(ct);

        await eventBus.PublishAsync(new UserDeletedDomainEvent(user.Id), ct);

        return Unit.Value;
    }
}
