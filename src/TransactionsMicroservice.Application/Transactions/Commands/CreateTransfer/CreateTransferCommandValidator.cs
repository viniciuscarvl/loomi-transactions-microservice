using FluentValidation;

namespace TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;

public sealed class CreateTransferCommandValidator : AbstractValidator<CreateTransferCommand>
{
    public CreateTransferCommandValidator()
    {
        RuleFor(x => x.SenderUserId).NotEmpty();
        RuleFor(x => x.ReceiverUserId).NotEmpty();
        RuleFor(x => x.SenderUserId)
            .NotEqual(x => x.ReceiverUserId)
            .WithMessage("Sender and receiver must be different.");
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
    }
}
