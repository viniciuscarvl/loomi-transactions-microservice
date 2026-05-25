using MediatR;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Errors;
using TransactionsMicroservice.Domain.Events;
using Unit = TransactionsMicroservice.Domain.Common.Unit;

namespace TransactionsMicroservice.Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandHandler(
    IUserRepository repository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
    : IRequestHandler<UpdateUserCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(UpdateUserCommand command, CancellationToken ct)
    {
        var user = await repository.GetByIdAsync(command.Id, ct);
        if (user is null)
            return UserErrors.NotFound;

        user.Update(command.Name, command.Email);
        repository.Update(user);
        await unitOfWork.SaveChangesAsync(ct);

        await eventBus.PublishAsync(
            new UserUpdatedDomainEvent(user.Id, user.Name, user.Email), ct);

        return Unit.Value;
    }
}
