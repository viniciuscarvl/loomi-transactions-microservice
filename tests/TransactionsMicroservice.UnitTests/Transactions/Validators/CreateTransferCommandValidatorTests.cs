using TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;

namespace TransactionsMicroservice.UnitTests.Transactions.Validators;

public sealed class CreateTransferCommandValidatorTests
{
    private readonly CreateTransferCommandValidator _validator = new();
    private static readonly Guid SenderId = Guid.NewGuid();
    private static readonly Guid ReceiverId = Guid.NewGuid();

    [Fact]
    public void Validate_WithValidData_Passes()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, ReceiverId, 100m, "Payment"));
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithZeroAmount_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, ReceiverId, 0m, "Payment"));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateTransferCommand.Amount));
    }

    [Fact]
    public void Validate_WithNegativeAmount_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, ReceiverId, -1m, "Payment"));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateTransferCommand.Amount));
    }

    [Fact]
    public void Validate_WithSameSenderAndReceiver_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, SenderId, 100m, "Payment"));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(CreateTransferCommand.SenderUserId));
    }

    [Fact]
    public void Validate_WithEmptyDescription_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, ReceiverId, 100m, ""));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(CreateTransferCommand.Description));
    }

    [Fact]
    public void Validate_WithDescriptionExceedingMaxLength_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, ReceiverId, 100m, new string('A', 501)));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_WithEmptySenderId_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(Guid.Empty, ReceiverId, 100m, "Payment"));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(CreateTransferCommand.SenderUserId));
    }

    [Fact]
    public void Validate_WithEmptyReceiverId_Fails()
    {
        var result = _validator.Validate(
            new CreateTransferCommand(SenderId, Guid.Empty, 100m, "Payment"));
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors,
            e => e.PropertyName == nameof(CreateTransferCommand.ReceiverUserId));
    }
}
