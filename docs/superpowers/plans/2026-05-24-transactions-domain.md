# Transactions Domain Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace the placeholder Users domain with a Transactions domain that records double-entry ledger transfers between users.

**Architecture:** Clean Architecture with CQRS via MediatR. Each transfer creates a `Transaction` aggregate plus two `LedgerEntry` children (Debit for sender, Credit for receiver) atomically in one `SaveChanges`. Three endpoints: POST create transfer, GET transfer by ID (with ledger entries), GET transfers by user (paginated summary).

**Tech Stack:** .NET 10, EF Core 10 + Npgsql (PostgreSQL), MediatR 14, AutoMapper 16, FluentValidation 12, MassTransit 9.1 + RabbitMQ, JWT Bearer auth (already configured in Program.cs), xUnit + Moq (unit tests), Testcontainers + Respawn (integration tests).

---

## File Map

**DELETE (User artifacts):**
- `src/TransactionsMicroservice.Domain/Entities/User.cs`
- `src/TransactionsMicroservice.Domain/Abstractions/IUserRepository.cs`
- `src/TransactionsMicroservice.Domain/Errors/UserErrors.cs`
- `src/TransactionsMicroservice.Domain/Events/UserCreatedDomainEvent.cs`
- `src/TransactionsMicroservice.Domain/Events/UserUpdatedDomainEvent.cs`
- `src/TransactionsMicroservice.Domain/Events/UserDeletedDomainEvent.cs`
- `src/TransactionsMicroservice.Application/Users/` (entire directory)
- `src/TransactionsMicroservice.Application/Common/DTOs/UserDto.cs`
- `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/UserConfiguration.cs`
- `src/TransactionsMicroservice.Infrastructure/Persistence/Repositories/UserRepository.cs`
- `src/TransactionsMicroservice.Infrastructure/Messaging/Consumers/UserCreatedEventConsumer.cs`
- `src/TransactionsMicroservice.Infrastructure/Persistence/Migrations/` (entire directory — will be regenerated)
- `src/TransactionsMicroservice.Contracts/Users/` (entire directory)
- `src/TransactionsMicroservice.API/Controllers/UsersController.cs`
- `tests/TransactionsMicroservice.UnitTests/Users/` (entire directory)
- `tests/TransactionsMicroservice.IntegrationTests/Users/` (entire directory)

**CREATE (Transaction artifacts):**
- `src/TransactionsMicroservice.Domain/Enums/TransactionStatus.cs`
- `src/TransactionsMicroservice.Domain/Enums/LedgerEntryType.cs`
- `src/TransactionsMicroservice.Domain/Entities/LedgerEntry.cs`
- `src/TransactionsMicroservice.Domain/Entities/Transaction.cs`
- `src/TransactionsMicroservice.Domain/Abstractions/ITransactionRepository.cs`
- `src/TransactionsMicroservice.Domain/Errors/TransactionErrors.cs`
- `src/TransactionsMicroservice.Domain/Events/TransactionCreatedDomainEvent.cs`
- `src/TransactionsMicroservice.Contracts/Transactions/TransactionCreatedEvent.cs`
- `src/TransactionsMicroservice.Application/Common/DTOs/LedgerEntryDto.cs`
- `src/TransactionsMicroservice.Application/Common/DTOs/TransferSummaryDto.cs`
- `src/TransactionsMicroservice.Application/Common/DTOs/TransferDetailsDto.cs`
- `src/TransactionsMicroservice.Application/Transactions/Mappings/TransactionMappingProfile.cs`
- `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommand.cs`
- `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommandValidator.cs`
- `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommandHandler.cs`
- `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/GetTransferByIdQuery.cs`
- `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/GetTransferByIdQueryHandler.cs`
- `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/GetTransfersByUserQuery.cs`
- `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/GetTransfersByUserQueryHandler.cs`
- `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/TransactionConfiguration.cs`
- `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/LedgerEntryConfiguration.cs`
- `src/TransactionsMicroservice.Infrastructure/Persistence/Repositories/TransactionRepository.cs`
- `src/TransactionsMicroservice.API/Controllers/TransactionsController.cs`
- `tests/TransactionsMicroservice.UnitTests/Domain/TransactionTests.cs`
- `tests/TransactionsMicroservice.UnitTests/Transactions/Commands/CreateTransferCommandHandlerTests.cs`
- `tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransferByIdQueryHandlerTests.cs`
- `tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransfersByUserQueryHandlerTests.cs`
- `tests/TransactionsMicroservice.UnitTests/Transactions/Validators/CreateTransferCommandValidatorTests.cs`
- `tests/TransactionsMicroservice.IntegrationTests/Transactions/TransactionRepositoryTests.cs`

**MODIFY:**
- `src/TransactionsMicroservice.Infrastructure/Persistence/ApplicationDbContext.cs`
- `src/TransactionsMicroservice.Infrastructure/DependencyInjection.cs`
- `src/TransactionsMicroservice.Infrastructure/Messaging/MassTransitEventBus.cs`

---

## Task 1: Cleanup — Delete all User artifacts

**Files:** All files listed under DELETE in the file map above.

- [ ] **Step 1: Delete User domain files**

```bash
rm src/TransactionsMicroservice.Domain/Entities/User.cs
rm src/TransactionsMicroservice.Domain/Abstractions/IUserRepository.cs
rm src/TransactionsMicroservice.Domain/Errors/UserErrors.cs
rm src/TransactionsMicroservice.Domain/Events/UserCreatedDomainEvent.cs
rm src/TransactionsMicroservice.Domain/Events/UserUpdatedDomainEvent.cs
rm src/TransactionsMicroservice.Domain/Events/UserDeletedDomainEvent.cs
```

- [ ] **Step 2: Delete User application files**

```bash
rm -rf src/TransactionsMicroservice.Application/Users/
rm src/TransactionsMicroservice.Application/Common/DTOs/UserDto.cs
```

- [ ] **Step 3: Delete User infrastructure files**

```bash
rm src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/UserConfiguration.cs
rm src/TransactionsMicroservice.Infrastructure/Persistence/Repositories/UserRepository.cs
rm src/TransactionsMicroservice.Infrastructure/Messaging/Consumers/UserCreatedEventConsumer.cs
rm -rf src/TransactionsMicroservice.Infrastructure/Persistence/Migrations/
```

- [ ] **Step 4: Delete User contracts, controller, and tests**

```bash
rm -rf src/TransactionsMicroservice.Contracts/Users/
rm src/TransactionsMicroservice.API/Controllers/UsersController.cs
rm -rf tests/TransactionsMicroservice.UnitTests/Users/
rm -rf tests/TransactionsMicroservice.IntegrationTests/Users/
```

- [ ] **Step 5: Verify files are gone**

```bash
find . -name '*User*' -not -path '*/.git/*'
```

Expected: no output (zero User* files remaining).

---

## Task 2: Domain Layer — Enums, Entities, Abstractions, Errors, Events

**Files:**
- Create: `src/TransactionsMicroservice.Domain/Enums/TransactionStatus.cs`
- Create: `src/TransactionsMicroservice.Domain/Enums/LedgerEntryType.cs`
- Create: `src/TransactionsMicroservice.Domain/Entities/LedgerEntry.cs`
- Create: `src/TransactionsMicroservice.Domain/Entities/Transaction.cs`
- Create: `src/TransactionsMicroservice.Domain/Abstractions/ITransactionRepository.cs`
- Create: `src/TransactionsMicroservice.Domain/Errors/TransactionErrors.cs`
- Create: `src/TransactionsMicroservice.Domain/Events/TransactionCreatedDomainEvent.cs`
- Create: `tests/TransactionsMicroservice.UnitTests/Domain/TransactionTests.cs`

- [ ] **Step 1: Write the failing domain unit test**

Create `tests/TransactionsMicroservice.UnitTests/Domain/TransactionTests.cs`:

```csharp
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.UnitTests.Domain;

public sealed class TransactionTests
{
    [Fact]
    public void Create_GeneratesCorrectLedgerEntries()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();

        var tx = Transaction.Create(senderId, receiverId, 100m, "Payment");

        Assert.NotEqual(Guid.Empty, tx.Id);
        Assert.Equal(senderId, tx.SenderUserId);
        Assert.Equal(receiverId, tx.ReceiverUserId);
        Assert.Equal(100m, tx.Amount);
        Assert.Equal("Payment", tx.Description);
        Assert.Equal(TransactionStatus.Completed, tx.Status);
        Assert.Equal(2, tx.LedgerEntries.Count);
        Assert.Contains(tx.LedgerEntries,
            e => e.UserId == senderId && e.EntryType == LedgerEntryType.Debit && e.Amount == 100m);
        Assert.Contains(tx.LedgerEntries,
            e => e.UserId == receiverId && e.EntryType == LedgerEntryType.Credit && e.Amount == 100m);
    }

    [Fact]
    public void Create_LedgerEntries_ShareSameCreatedAt()
    {
        var tx = Transaction.Create(Guid.NewGuid(), Guid.NewGuid(), 50m, "Split");

        Assert.Equal(tx.CreatedAt, tx.LedgerEntries[0].CreatedAt);
        Assert.Equal(tx.CreatedAt, tx.LedgerEntries[1].CreatedAt);
    }
}
```

- [ ] **Step 2: Run the test to verify it fails**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~TransactionTests" -v minimal
```

Expected: compilation error — `Transaction`, `LedgerEntry`, `TransactionStatus`, `LedgerEntryType` not yet defined.

- [ ] **Step 3: Create the enums**

Create `src/TransactionsMicroservice.Domain/Enums/TransactionStatus.cs`:

```csharp
namespace TransactionsMicroservice.Domain.Enums;

public enum TransactionStatus
{
    Completed
}
```

Create `src/TransactionsMicroservice.Domain/Enums/LedgerEntryType.cs`:

```csharp
namespace TransactionsMicroservice.Domain.Enums;

public enum LedgerEntryType
{
    Debit,
    Credit
}
```

- [ ] **Step 4: Create LedgerEntry entity**

Create `src/TransactionsMicroservice.Domain/Entities/LedgerEntry.cs`:

```csharp
using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.Domain.Entities;

public sealed class LedgerEntry
{
    private LedgerEntry() { }

    public Guid Id { get; private set; }
    public Guid TransactionId { get; private set; }
    public Guid UserId { get; private set; }
    public LedgerEntryType EntryType { get; private set; }
    public decimal Amount { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    internal static LedgerEntry Create(
        Guid transactionId,
        Guid userId,
        LedgerEntryType entryType,
        decimal amount,
        DateTimeOffset createdAt) => new()
    {
        Id = Guid.NewGuid(),
        TransactionId = transactionId,
        UserId = userId,
        EntryType = entryType,
        Amount = amount,
        CreatedAt = createdAt
    };
}
```

- [ ] **Step 5: Create Transaction entity**

Create `src/TransactionsMicroservice.Domain/Entities/Transaction.cs`:

```csharp
using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.Domain.Entities;

public sealed class Transaction
{
    private Transaction() { }
    private List<LedgerEntry> _ledgerEntries = new();

    public Guid Id { get; private set; }
    public Guid SenderUserId { get; private set; }
    public Guid ReceiverUserId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public TransactionStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyList<LedgerEntry> LedgerEntries => _ledgerEntries.AsReadOnly();

    public static Transaction Create(
        Guid senderUserId,
        Guid receiverUserId,
        decimal amount,
        string description)
    {
        var now = DateTimeOffset.UtcNow;
        var transaction = new Transaction
        {
            Id = Guid.NewGuid(),
            SenderUserId = senderUserId,
            ReceiverUserId = receiverUserId,
            Amount = amount,
            Description = description,
            Status = TransactionStatus.Completed,
            CreatedAt = now
        };
        transaction._ledgerEntries.Add(
            LedgerEntry.Create(transaction.Id, senderUserId, LedgerEntryType.Debit, amount, now));
        transaction._ledgerEntries.Add(
            LedgerEntry.Create(transaction.Id, receiverUserId, LedgerEntryType.Credit, amount, now));
        return transaction;
    }
}
```

- [ ] **Step 6: Create ITransactionRepository**

Create `src/TransactionsMicroservice.Domain/Abstractions/ITransactionRepository.cs`:

```csharp
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Domain.Abstractions;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<Transaction?> GetByIdWithEntriesAsync(Guid id, CancellationToken ct = default);
    Task<PagedList<Transaction>> GetByUserIdAsync(
        Guid userId, int pageNumber, int pageSize, CancellationToken ct = default);
}
```

- [ ] **Step 7: Create TransactionErrors**

Create `src/TransactionsMicroservice.Domain/Errors/TransactionErrors.cs`:

```csharp
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Domain.Errors;

public static class TransactionErrors
{
    public static readonly Error NotFound = new("Transaction.NotFound", "Transaction was not found.");
}
```

- [ ] **Step 8: Create TransactionCreatedDomainEvent**

Create `src/TransactionsMicroservice.Domain/Events/TransactionCreatedDomainEvent.cs`:

```csharp
using TransactionsMicroservice.Domain.Abstractions;

namespace TransactionsMicroservice.Domain.Events;

public record TransactionCreatedDomainEvent(
    Guid TransactionId,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    DateTimeOffset CreatedAt) : IDomainEvent;
```

- [ ] **Step 9: Run the domain test to verify it passes**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~TransactionTests" -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 10: Commit**

```bash
git add src/TransactionsMicroservice.Domain/ tests/TransactionsMicroservice.UnitTests/Domain/
git commit -m "feat: add Transaction domain entities, enums, abstractions, and errors"
```

---

## Task 3: Contracts — TransactionCreatedEvent

**Files:**
- Create: `src/TransactionsMicroservice.Contracts/Transactions/TransactionCreatedEvent.cs`

- [ ] **Step 1: Create the integration event**

Create `src/TransactionsMicroservice.Contracts/Transactions/TransactionCreatedEvent.cs`:

```csharp
namespace TransactionsMicroservice.Contracts.Transactions;

public record TransactionCreatedEvent(
    Guid TransactionId,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    DateTimeOffset CreatedAt);
```

- [ ] **Step 2: Commit**

```bash
git add src/TransactionsMicroservice.Contracts/
git commit -m "feat: add TransactionCreatedEvent integration contract"
```

---

## Task 4: Application — DTOs and AutoMapper Profile

**Files:**
- Create: `src/TransactionsMicroservice.Application/Common/DTOs/LedgerEntryDto.cs`
- Create: `src/TransactionsMicroservice.Application/Common/DTOs/TransferSummaryDto.cs`
- Create: `src/TransactionsMicroservice.Application/Common/DTOs/TransferDetailsDto.cs`
- Create: `src/TransactionsMicroservice.Application/Transactions/Mappings/TransactionMappingProfile.cs`

- [ ] **Step 1: Create DTOs**

Create `src/TransactionsMicroservice.Application/Common/DTOs/LedgerEntryDto.cs`:

```csharp
namespace TransactionsMicroservice.Application.Common.DTOs;

public record LedgerEntryDto(
    Guid Id,
    Guid UserId,
    string EntryType,
    decimal Amount,
    DateTimeOffset CreatedAt);
```

Create `src/TransactionsMicroservice.Application/Common/DTOs/TransferSummaryDto.cs`:

```csharp
namespace TransactionsMicroservice.Application.Common.DTOs;

public record TransferSummaryDto(
    Guid Id,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    string Status,
    DateTimeOffset CreatedAt);
```

Create `src/TransactionsMicroservice.Application/Common/DTOs/TransferDetailsDto.cs`:

```csharp
namespace TransactionsMicroservice.Application.Common.DTOs;

public record TransferDetailsDto(
    Guid Id,
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<LedgerEntryDto> LedgerEntries);
```

- [ ] **Step 2: Create the AutoMapper profile**

Create `src/TransactionsMicroservice.Application/Transactions/Mappings/TransactionMappingProfile.cs`:

```csharp
using AutoMapper;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Application.Transactions.Mappings;

public sealed class TransactionMappingProfile : Profile
{
    public TransactionMappingProfile()
    {
        CreateMap<LedgerEntry, LedgerEntryDto>()
            .ForMember(d => d.EntryType, o => o.MapFrom(s => s.EntryType.ToString()));

        CreateMap<Transaction, TransferSummaryDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Transaction, TransferDetailsDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()));
    }
}
```

- [ ] **Step 3: Write a mapping unit test**

Create `tests/TransactionsMicroservice.UnitTests/Transactions/Mappings/TransactionMappingProfileTests.cs`:

```csharp
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Application.Transactions.Mappings;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;

namespace TransactionsMicroservice.UnitTests.Transactions.Mappings;

public sealed class TransactionMappingProfileTests
{
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<TransactionMappingProfile>(),
        NullLoggerFactory.Instance)
        .CreateMapper();

    [Fact]
    public void Map_Transaction_To_TransferDetailsDto_IncludesLedgerEntries()
    {
        var tx = Transaction.Create(Guid.NewGuid(), Guid.NewGuid(), 100m, "Test");

        var dto = _mapper.Map<TransferDetailsDto>(tx);

        Assert.Equal(tx.Id, dto.Id);
        Assert.Equal(100m, dto.Amount);
        Assert.Equal("Completed", dto.Status);
        Assert.Equal(2, dto.LedgerEntries.Count);
        Assert.Contains(dto.LedgerEntries, e => e.EntryType == "Debit");
        Assert.Contains(dto.LedgerEntries, e => e.EntryType == "Credit");
    }

    [Fact]
    public void Map_Transaction_To_TransferSummaryDto_ExcludesLedgerEntries()
    {
        var tx = Transaction.Create(Guid.NewGuid(), Guid.NewGuid(), 50m, "Summary");

        var dto = _mapper.Map<TransferSummaryDto>(tx);

        Assert.Equal(tx.Id, dto.Id);
        Assert.Equal(50m, dto.Amount);
        Assert.Equal("Completed", dto.Status);
    }
}
```

- [ ] **Step 4: Run the mapping test**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~TransactionMappingProfileTests" -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 5: Commit**

```bash
git add src/TransactionsMicroservice.Application/Common/DTOs/ src/TransactionsMicroservice.Application/Transactions/Mappings/ tests/TransactionsMicroservice.UnitTests/Transactions/Mappings/
git commit -m "feat: add transfer DTOs and AutoMapper profile"
```

---

## Task 5: CreateTransfer — Command, Validator, Handler (TDD)

**Files:**
- Create: `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommand.cs`
- Create: `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommandValidator.cs`
- Create: `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommandHandler.cs`
- Create: `tests/TransactionsMicroservice.UnitTests/Transactions/Commands/CreateTransferCommandHandlerTests.cs`
- Create: `tests/TransactionsMicroservice.UnitTests/Transactions/Validators/CreateTransferCommandValidatorTests.cs`

- [ ] **Step 1: Write the failing handler test**

Create `tests/TransactionsMicroservice.UnitTests/Transactions/Commands/CreateTransferCommandHandlerTests.cs`:

```csharp
using Moq;
using TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.UnitTests.Transactions.Commands;

public sealed class CreateTransferCommandHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IEventBus> _eventBusMock = new();
    private readonly CreateTransferCommandHandler _handler;

    public CreateTransferCommandHandlerTests()
    {
        _handler = new CreateTransferCommandHandler(
            _repoMock.Object, _uowMock.Object, _eventBusMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidData_CreatesTransactionAndReturnsId()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var command = new CreateTransferCommand(senderId, receiverId, 100m, "Payment");

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);
        _repoMock.Verify(r =>
            r.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u =>
            u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _eventBusMock.Verify(e =>
            e.PublishAsync(It.IsAny<TransactionCreatedDomainEvent>(),
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatedTransaction_HasCorrectLedgerEntries()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        Transaction? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Transaction>(), It.IsAny<CancellationToken>()))
            .Callback<Transaction, CancellationToken>((t, _) => captured = t)
            .Returns(Task.CompletedTask);

        await _handler.Handle(
            new CreateTransferCommand(senderId, receiverId, 250m, "Test"), CancellationToken.None);

        Assert.NotNull(captured);
        Assert.Equal(2, captured.LedgerEntries.Count);
        Assert.Contains(captured.LedgerEntries,
            e => e.UserId == senderId && e.EntryType == LedgerEntryType.Debit && e.Amount == 250m);
        Assert.Contains(captured.LedgerEntries,
            e => e.UserId == receiverId && e.EntryType == LedgerEntryType.Credit && e.Amount == 250m);
    }
}
```

- [ ] **Step 2: Run the test to verify it fails (compile error)**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~CreateTransferCommandHandlerTests" -v minimal
```

Expected: compile error — `CreateTransferCommand` and `CreateTransferCommandHandler` not yet defined.

- [ ] **Step 3: Create the command and handler**

Create `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommand.cs`:

```csharp
using MediatR;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;

public sealed record CreateTransferCommand(
    Guid SenderUserId,
    Guid ReceiverUserId,
    decimal Amount,
    string Description) : IRequest<Result<Guid>>;
```

Create `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommandHandler.cs`:

```csharp
using MediatR;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;

public sealed class CreateTransferCommandHandler(
    ITransactionRepository repository,
    IUnitOfWork unitOfWork,
    IEventBus eventBus)
    : IRequestHandler<CreateTransferCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateTransferCommand command, CancellationToken ct)
    {
        var transaction = Transaction.Create(
            command.SenderUserId,
            command.ReceiverUserId,
            command.Amount,
            command.Description);

        await repository.AddAsync(transaction, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await eventBus.PublishAsync(
            new TransactionCreatedDomainEvent(
                transaction.Id,
                transaction.SenderUserId,
                transaction.ReceiverUserId,
                transaction.Amount,
                transaction.Description,
                transaction.CreatedAt), ct);

        return transaction.Id;
    }
}
```

- [ ] **Step 4: Run handler tests to verify they pass**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~CreateTransferCommandHandlerTests" -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 5: Write the failing validator test**

Create `tests/TransactionsMicroservice.UnitTests/Transactions/Validators/CreateTransferCommandValidatorTests.cs`:

```csharp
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
```

- [ ] **Step 6: Run validator test to verify it fails (compile error)**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~CreateTransferCommandValidatorTests" -v minimal
```

Expected: compile error — `CreateTransferCommandValidator` not yet defined.

- [ ] **Step 7: Create the validator**

Create `src/TransactionsMicroservice.Application/Transactions/Commands/CreateTransfer/CreateTransferCommandValidator.cs`:

```csharp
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
```

- [ ] **Step 8: Run validator tests to verify they pass**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~CreateTransferCommandValidatorTests" -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 8`

- [ ] **Step 9: Commit**

```bash
git add src/TransactionsMicroservice.Application/Transactions/Commands/ tests/TransactionsMicroservice.UnitTests/Transactions/Commands/ tests/TransactionsMicroservice.UnitTests/Transactions/Validators/
git commit -m "feat: implement CreateTransfer command with handler and validator"
```

---

## Task 6: GetTransferById — Query and Handler (TDD)

**Files:**
- Create: `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/GetTransferByIdQuery.cs`
- Create: `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/GetTransferByIdQueryHandler.cs`
- Create: `tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransferByIdQueryHandlerTests.cs`

- [ ] **Step 1: Write the failing query handler test**

Create `tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransferByIdQueryHandlerTests.cs`:

```csharp
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Application.Transactions.Mappings;
using TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Errors;

namespace TransactionsMicroservice.UnitTests.Transactions.Queries;

public sealed class GetTransferByIdQueryHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<TransactionMappingProfile>(),
        NullLoggerFactory.Instance)
        .CreateMapper();
    private readonly GetTransferByIdQueryHandler _handler;

    public GetTransferByIdQueryHandlerTests()
    {
        _handler = new GetTransferByIdQueryHandler(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WhenTransactionExists_ReturnsTransferDetailsDto()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var tx = Transaction.Create(senderId, receiverId, 50m, "Test payment");
        _repoMock
            .Setup(r => r.GetByIdWithEntriesAsync(tx.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tx);

        var result = await _handler.Handle(new GetTransferByIdQuery(tx.Id), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(tx.Id, result.Value.Id);
        Assert.Equal(50m, result.Value.Amount);
        Assert.Equal("Test payment", result.Value.Description);
        Assert.Equal("Completed", result.Value.Status);
        Assert.Equal(2, result.Value.LedgerEntries.Count);
    }

    [Fact]
    public async Task Handle_WhenNotFound_ReturnsNotFoundError()
    {
        _repoMock
            .Setup(r => r.GetByIdWithEntriesAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Transaction?)null);

        var result = await _handler.Handle(
            new GetTransferByIdQuery(Guid.NewGuid()), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(TransactionErrors.NotFound.Code, result.Error.Code);
    }
}
```

- [ ] **Step 2: Run the test to verify it fails (compile error)**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~GetTransferByIdQueryHandlerTests" -v minimal
```

Expected: compile error — `GetTransferByIdQuery` and `GetTransferByIdQueryHandler` not yet defined.

- [ ] **Step 3: Create the query and handler**

Create `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/GetTransferByIdQuery.cs`:

```csharp
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;

public sealed record GetTransferByIdQuery(Guid Id) : IRequest<Result<TransferDetailsDto>>;
```

Create `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/GetTransferByIdQueryHandler.cs`:

```csharp
using AutoMapper;
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Errors;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;

public sealed class GetTransferByIdQueryHandler(ITransactionRepository repository, IMapper mapper)
    : IRequestHandler<GetTransferByIdQuery, Result<TransferDetailsDto>>
{
    public async Task<Result<TransferDetailsDto>> Handle(GetTransferByIdQuery query, CancellationToken ct)
    {
        var transaction = await repository.GetByIdWithEntriesAsync(query.Id, ct);
        if (transaction is null)
            return TransactionErrors.NotFound;

        return mapper.Map<TransferDetailsDto>(transaction);
    }
}
```

- [ ] **Step 4: Run tests to verify they pass**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~GetTransferByIdQueryHandlerTests" -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 2`

- [ ] **Step 5: Commit**

```bash
git add src/TransactionsMicroservice.Application/Transactions/Queries/GetTransferById/ tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransferByIdQueryHandlerTests.cs
git commit -m "feat: implement GetTransferById query with handler"
```

---

## Task 7: GetTransfersByUser — Query and Handler (TDD)

**Files:**
- Create: `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/GetTransfersByUserQuery.cs`
- Create: `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/GetTransfersByUserQueryHandler.cs`
- Create: `tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransfersByUserQueryHandlerTests.cs`

- [ ] **Step 1: Write the failing query handler test**

Create `tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransfersByUserQueryHandlerTests.cs`:

```csharp
using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Application.Transactions.Mappings;
using TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.UnitTests.Transactions.Queries;

public sealed class GetTransfersByUserQueryHandlerTests
{
    private readonly Mock<ITransactionRepository> _repoMock = new();
    private readonly IMapper _mapper = new MapperConfiguration(
        cfg => cfg.AddProfile<TransactionMappingProfile>(),
        NullLoggerFactory.Instance)
        .CreateMapper();
    private readonly GetTransfersByUserQueryHandler _handler;

    public GetTransfersByUserQueryHandlerTests()
    {
        _handler = new GetTransfersByUserQueryHandler(_repoMock.Object, _mapper);
    }

    [Fact]
    public async Task Handle_ReturnsPagedTransferSummaries()
    {
        var userId = Guid.NewGuid();
        var tx1 = Transaction.Create(userId, Guid.NewGuid(), 100m, "sent");
        var tx2 = Transaction.Create(Guid.NewGuid(), userId, 200m, "received");
        var pagedData = new PagedList<Transaction>([tx1, tx2], 1, 10, 2);

        _repoMock
            .Setup(r => r.GetByUserIdAsync(userId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagedData);

        var result = await _handler.Handle(
            new GetTransfersByUserQuery(userId, 1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal(1, result.Value.PageNumber);
        Assert.Equal(10, result.Value.PageSize);
    }

    [Fact]
    public async Task Handle_EmptyResult_ReturnsEmptyPagedList()
    {
        var userId = Guid.NewGuid();
        var emptyPaged = new PagedList<Transaction>([], 1, 10, 0);
        _repoMock
            .Setup(r => r.GetByUserIdAsync(userId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(emptyPaged);

        var result = await _handler.Handle(
            new GetTransfersByUserQuery(userId, 1, 10), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(0, result.Value.TotalCount);
        Assert.Empty(result.Value.Items);
    }
}
```

- [ ] **Step 2: Run the test to verify it fails (compile error)**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ --filter "FullyQualifiedName~GetTransfersByUserQueryHandlerTests" -v minimal
```

Expected: compile error — `GetTransfersByUserQuery` and `GetTransfersByUserQueryHandler` not yet defined.

- [ ] **Step 3: Create the query and handler**

Create `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/GetTransfersByUserQuery.cs`:

```csharp
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;

public sealed record GetTransfersByUserQuery(
    Guid UserId,
    int PageNumber,
    int PageSize) : IRequest<Result<PagedList<TransferSummaryDto>>>;
```

Create `src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/GetTransfersByUserQueryHandler.cs`:

```csharp
using AutoMapper;
using MediatR;
using TransactionsMicroservice.Application.Common.DTOs;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;

namespace TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;

public sealed class GetTransfersByUserQueryHandler(ITransactionRepository repository, IMapper mapper)
    : IRequestHandler<GetTransfersByUserQuery, Result<PagedList<TransferSummaryDto>>>
{
    public async Task<Result<PagedList<TransferSummaryDto>>> Handle(
        GetTransfersByUserQuery query, CancellationToken ct)
    {
        var paged = await repository.GetByUserIdAsync(
            query.UserId, query.PageNumber, query.PageSize, ct);
        var dtos = mapper.Map<List<TransferSummaryDto>>(paged.Items);
        return new PagedList<TransferSummaryDto>(dtos, paged.PageNumber, paged.PageSize, paged.TotalCount);
    }
}
```

- [ ] **Step 4: Run all unit tests to verify they all pass**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ -v minimal
```

Expected: all tests pass, 0 failures.

- [ ] **Step 5: Commit**

```bash
git add src/TransactionsMicroservice.Application/Transactions/Queries/GetTransfersByUser/ tests/TransactionsMicroservice.UnitTests/Transactions/Queries/GetTransfersByUserQueryHandlerTests.cs
git commit -m "feat: implement GetTransfersByUser query with handler"
```

---

## Task 8: Infrastructure — EF Core Configurations, Repository, and DbContext

**Files:**
- Modify: `src/TransactionsMicroservice.Infrastructure/Persistence/ApplicationDbContext.cs`
- Create: `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/TransactionConfiguration.cs`
- Create: `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/LedgerEntryConfiguration.cs`
- Create: `src/TransactionsMicroservice.Infrastructure/Persistence/Repositories/TransactionRepository.cs`

- [ ] **Step 1: Update ApplicationDbContext**

Replace the full content of `src/TransactionsMicroservice.Infrastructure/Persistence/ApplicationDbContext.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence;

internal sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
```

- [ ] **Step 2: Create TransactionConfiguration**

Create `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/TransactionConfiguration.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence.Configurations;

internal sealed class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("transactions");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id");
        builder.Property(t => t.SenderUserId).HasColumnName("sender_user_id").IsRequired();
        builder.Property(t => t.ReceiverUserId).HasColumnName("receiver_user_id").IsRequired();
        builder.Property(t => t.Amount).HasColumnName("amount").HasPrecision(18, 4).IsRequired();
        builder.Property(t => t.Description)
            .HasColumnName("description").HasMaxLength(500).IsRequired();
        builder.Property(t => t.Status)
            .HasColumnName("status").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.HasMany(t => t.LedgerEntries)
            .WithOne()
            .HasForeignKey(e => e.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(t => t.LedgerEntries).HasField("_ledgerEntries");
    }
}
```

- [ ] **Step 3: Create LedgerEntryConfiguration**

Create `src/TransactionsMicroservice.Infrastructure/Persistence/Configurations/LedgerEntryConfiguration.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence.Configurations;

internal sealed class LedgerEntryConfiguration : IEntityTypeConfiguration<LedgerEntry>
{
    public void Configure(EntityTypeBuilder<LedgerEntry> builder)
    {
        builder.ToTable("ledger_entries");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id");
        builder.Property(e => e.TransactionId).HasColumnName("transaction_id").IsRequired();
        builder.Property(e => e.UserId).HasColumnName("user_id").IsRequired();
        builder.Property(e => e.EntryType)
            .HasColumnName("entry_type").HasConversion<string>().HasMaxLength(10).IsRequired();
        builder.Property(e => e.Amount)
            .HasColumnName("amount").HasPrecision(18, 4).IsRequired();
        builder.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();
    }
}
```

- [ ] **Step 4: Create TransactionRepository**

Create `src/TransactionsMicroservice.Infrastructure/Persistence/Repositories/TransactionRepository.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Common;
using TransactionsMicroservice.Domain.Entities;

namespace TransactionsMicroservice.Infrastructure.Persistence.Repositories;

internal sealed class TransactionRepository(ApplicationDbContext context)
    : Repository<Transaction>(context), ITransactionRepository
{
    private readonly ApplicationDbContext _context = context;

    public Task<Transaction?> GetByIdWithEntriesAsync(Guid id, CancellationToken ct = default)
        => _context.Transactions
            .Include(t => t.LedgerEntries)
            .FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<PagedList<Transaction>> GetByUserIdAsync(
        Guid userId, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Transactions
            .Where(t => t.SenderUserId == userId || t.ReceiverUserId == userId)
            .OrderByDescending(t => t.CreatedAt);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedList<Transaction>(items, pageNumber, pageSize, total);
    }
}
```

- [ ] **Step 5: Verify it compiles**

```bash
dotnet build src/TransactionsMicroservice.Infrastructure/ -v minimal
```

Expected: `Build succeeded` with 0 errors.

- [ ] **Step 6: Commit**

```bash
git add src/TransactionsMicroservice.Infrastructure/Persistence/
git commit -m "feat: add Transaction and LedgerEntry EF configurations and repository"
```

---

## Task 9: Infrastructure — Migration and DI Wiring

**Files:**
- Modify: `src/TransactionsMicroservice.Infrastructure/DependencyInjection.cs`
- Modify: `src/TransactionsMicroservice.Infrastructure/Messaging/MassTransitEventBus.cs`
- Generate: `src/TransactionsMicroservice.Infrastructure/Persistence/Migrations/` (via dotnet ef)

- [ ] **Step 1: Update DependencyInjection.cs**

Replace the full content of `src/TransactionsMicroservice.Infrastructure/DependencyInjection.cs`:

```csharp
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Infrastructure.Messaging;
using TransactionsMicroservice.Infrastructure.Persistence;
using TransactionsMicroservice.Infrastructure.Persistence.Repositories;

namespace TransactionsMicroservice.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ITransactionRepository, TransactionRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEventBus, MassTransitEventBus>();

        services.AddMassTransit(bus =>
        {
            bus.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(configuration["RabbitMq:Host"], h =>
                {
                    h.Username(configuration["RabbitMq:Username"]!);
                    h.Password(configuration["RabbitMq:Password"]!);
                });

                cfg.ConfigureEndpoints(ctx);
            });
        });

        return services;
    }
}
```

- [ ] **Step 2: Update MassTransitEventBus.cs**

Replace the full content of `src/TransactionsMicroservice.Infrastructure/Messaging/MassTransitEventBus.cs`:

```csharp
using MassTransit;
using TransactionsMicroservice.Contracts.Transactions;
using TransactionsMicroservice.Domain.Abstractions;
using TransactionsMicroservice.Domain.Events;

namespace TransactionsMicroservice.Infrastructure.Messaging;

internal sealed class MassTransitEventBus(IPublishEndpoint endpoint) : IEventBus
{
    public Task PublishAsync<T>(T message, CancellationToken ct = default) where T : class, IDomainEvent
        => message switch
        {
            TransactionCreatedDomainEvent e => endpoint.Publish(
                new TransactionCreatedEvent(
                    e.TransactionId,
                    e.SenderUserId,
                    e.ReceiverUserId,
                    e.Amount,
                    e.Description,
                    e.CreatedAt), ct),
            _ => endpoint.Publish(message, ct)
        };
}
```

- [ ] **Step 3: Generate the EF migration**

```bash
dotnet ef migrations add InitialCreate \
    --project src/TransactionsMicroservice.Infrastructure \
    --startup-project src/TransactionsMicroservice.API \
    --output-dir Persistence/Migrations
```

Expected output (last lines):
```
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

This creates three files in `src/TransactionsMicroservice.Infrastructure/Persistence/Migrations/`:
- `<timestamp>_InitialCreate.cs`
- `<timestamp>_InitialCreate.Designer.cs`
- `ApplicationDbContextModelSnapshot.cs`

- [ ] **Step 4: Verify the generated migration creates the correct tables**

Open the generated `*_InitialCreate.cs` and confirm it contains:
- `migrationBuilder.CreateTable(name: "transactions", ...)` with columns: `id`, `sender_user_id`, `receiver_user_id`, `amount`, `description`, `status`, `created_at`
- `migrationBuilder.CreateTable(name: "ledger_entries", ...)` with columns: `id`, `transaction_id`, `user_id`, `entry_type`, `amount`, `created_at`
- A foreign key from `ledger_entries.transaction_id` → `transactions.id`

If the migration looks wrong (e.g., still references `users` table), delete the Migrations folder and re-run step 3 after fixing the entity configuration.

- [ ] **Step 5: Build the full solution**

```bash
dotnet build TransactionsMicroservice.slnx -v minimal
```

Expected: `Build succeeded` with 0 errors.

- [ ] **Step 6: Commit**

```bash
git add src/TransactionsMicroservice.Infrastructure/
git commit -m "feat: wire infrastructure DI, update event bus, and add initial migration"
```

---

## Task 10: Integration Tests — TransactionRepository

**Files:**
- Create: `tests/TransactionsMicroservice.IntegrationTests/Transactions/TransactionRepositoryTests.cs`

> **Prerequisite:** Docker must be running (Testcontainers starts a `postgres:17-alpine` container automatically).

- [ ] **Step 1: Write the integration tests**

Create `tests/TransactionsMicroservice.IntegrationTests/Transactions/TransactionRepositoryTests.cs`:

```csharp
using Microsoft.EntityFrameworkCore;
using TransactionsMicroservice.Domain.Entities;
using TransactionsMicroservice.Domain.Enums;
using TransactionsMicroservice.Infrastructure.Persistence;
using TransactionsMicroservice.Infrastructure.Persistence.Repositories;
using TransactionsMicroservice.IntegrationTests.Infrastructure;

namespace TransactionsMicroservice.IntegrationTests.Transactions;

public sealed class TransactionRepositoryTests(PostgresContainerFixture fixture)
    : IntegrationTestBase(fixture)
{
    private async Task<Transaction> SeedTransactionAsync(
        Guid? senderId = null, Guid? receiverId = null, decimal amount = 100m)
    {
        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var uow = new UnitOfWork(ctx);
        var tx = Transaction.Create(
            senderId ?? Guid.NewGuid(),
            receiverId ?? Guid.NewGuid(),
            amount,
            "Seed payment");
        await repo.AddAsync(tx);
        await uow.SaveChangesAsync();
        return tx;
    }

    [Fact]
    public async Task AddAsync_PersistsTransactionWithLedgerEntries()
    {
        var senderId = Guid.NewGuid();
        var receiverId = Guid.NewGuid();
        var tx = Transaction.Create(senderId, receiverId, 250m, "Test transfer");

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var uow = new UnitOfWork(ctx);
        await repo.AddAsync(tx);
        await uow.SaveChangesAsync();

        await using var verifyCtx = CreateDbContext();
        var found = await verifyCtx.Transactions
            .Include(t => t.LedgerEntries)
            .FirstOrDefaultAsync(t => t.Id == tx.Id);

        Assert.NotNull(found);
        Assert.Equal(250m, found.Amount);
        Assert.Equal(TransactionStatus.Completed, found.Status);
        Assert.Equal(2, found.LedgerEntries.Count);
        Assert.Contains(found.LedgerEntries,
            e => e.UserId == senderId && e.EntryType == LedgerEntryType.Debit);
        Assert.Contains(found.LedgerEntries,
            e => e.UserId == receiverId && e.EntryType == LedgerEntryType.Credit);
    }

    [Fact]
    public async Task GetByIdWithEntriesAsync_WhenExists_ReturnsWithLedgerEntries()
    {
        var seeded = await SeedTransactionAsync();

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var found = await repo.GetByIdWithEntriesAsync(seeded.Id);

        Assert.NotNull(found);
        Assert.Equal(seeded.Id, found.Id);
        Assert.Equal(2, found.LedgerEntries.Count);
    }

    [Fact]
    public async Task GetByIdWithEntriesAsync_WhenNotExists_ReturnsNull()
    {
        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var found = await repo.GetByIdWithEntriesAsync(Guid.NewGuid());

        Assert.Null(found);
    }

    [Fact]
    public async Task GetByUserIdAsync_ReturnsBothSentAndReceived()
    {
        var userId = Guid.NewGuid();
        await SeedTransactionAsync(senderId: userId, amount: 100m);
        await SeedTransactionAsync(receiverId: userId, amount: 200m);
        await SeedTransactionAsync(); // unrelated

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var paged = await repo.GetByUserIdAsync(userId, 1, 10);

        Assert.Equal(2, paged.TotalCount);
        Assert.Equal(2, paged.Items.Count);
    }

    [Fact]
    public async Task GetByUserIdAsync_Pagination_WorksCorrectly()
    {
        var userId = Guid.NewGuid();
        for (var i = 0; i < 5; i++)
            await SeedTransactionAsync(senderId: userId);

        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var paged = await repo.GetByUserIdAsync(userId, pageNumber: 1, pageSize: 3);

        Assert.Equal(5, paged.TotalCount);
        Assert.Equal(3, paged.Items.Count);
        Assert.Equal(2, paged.TotalPages);
        Assert.True(paged.HasNextPage);
        Assert.False(paged.HasPreviousPage);
    }

    [Fact]
    public async Task GetByUserIdAsync_WhenNoTransactions_ReturnsEmpty()
    {
        await using var ctx = CreateDbContext();
        var repo = new TransactionRepository(ctx);
        var paged = await repo.GetByUserIdAsync(Guid.NewGuid(), 1, 10);

        Assert.Equal(0, paged.TotalCount);
        Assert.Empty(paged.Items);
    }
}
```

- [ ] **Step 2: Run integration tests**

```bash
dotnet test tests/TransactionsMicroservice.IntegrationTests/ -v minimal
```

Expected: `Passed! - Failed: 0, Passed: 5`

(Docker must be running. First run may take ~30s to pull the PostgreSQL image.)

- [ ] **Step 3: Commit**

```bash
git add tests/TransactionsMicroservice.IntegrationTests/Transactions/
git commit -m "test: add integration tests for TransactionRepository"
```

---

## Task 11: API Controller and Build Verification

**Files:**
- Create: `src/TransactionsMicroservice.API/Controllers/TransactionsController.cs`

- [ ] **Step 1: Create the controller**

Create `src/TransactionsMicroservice.API/Controllers/TransactionsController.cs`:

```csharp
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TransactionsMicroservice.API.Extensions;
using TransactionsMicroservice.Application.Transactions.Commands.CreateTransfer;
using TransactionsMicroservice.Application.Transactions.Queries.GetTransferById;
using TransactionsMicroservice.Application.Transactions.Queries.GetTransfersByUser;

namespace TransactionsMicroservice.API.Controllers;

[ApiController]
[Authorize]
[Route("transactions")]
public sealed class TransactionsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTransfer(
        [FromBody] CreateTransferCommand command,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(command, ct);
        return this.ToCreatedResult(
            result,
            actionName: nameof(GetTransferById),
            routeValues: new { id = result.IsSuccess ? result.Value : Guid.Empty });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTransferById(Guid id, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetTransferByIdQuery(id), ct);
        return this.ToOkResult(result);
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetTransfersByUser(
        Guid userId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetTransfersByUserQuery(userId, pageNumber, pageSize), ct);
        return this.ToOkResult(result);
    }
}
```

- [ ] **Step 2: Build the full solution**

```bash
dotnet build TransactionsMicroservice.slnx -v minimal
```

Expected: `Build succeeded. 0 Error(s)` (warnings about package vulnerabilities inherited from template are acceptable).

- [ ] **Step 3: Run all unit tests**

```bash
dotnet test tests/TransactionsMicroservice.UnitTests/ -v minimal
```

Expected: all tests pass, 0 failures.

- [ ] **Step 4: Commit**

```bash
git add src/TransactionsMicroservice.API/Controllers/TransactionsController.cs
git commit -m "feat: add TransactionsController with create, get-by-id, and get-by-user endpoints"
```

---

## Spec Coverage Checklist

| Requirement | Task |
|---|---|
| PostgreSQL via EF Core 10 | Task 8, 9 |
| POST /transactions — create transfer | Task 5, 11 |
| GET /transactions/{id} — transfer details | Task 6, 11 |
| GET /transactions/user/{userId} — user's transfers | Task 7, 11 |
| Double-entry ledger (Debit + Credit per transfer) | Task 2, 5 |
| JWT authorization on all endpoints | Task 11 (inherited via `[Authorize]`) |
| TransactionCreatedEvent published to RabbitMQ | Task 3, 5, 9 |
| Validation (amount > 0, sender ≠ receiver, etc.) | Task 5 |
| Unit tests | Tasks 2–7 |
| Integration tests | Task 10 |
