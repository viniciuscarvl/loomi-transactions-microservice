# TransactionsMicroservice

Microserviço de transferências financeiras em .NET 10 com Clean Architecture, CQRS, ledger de dupla entrada, EF Core (PostgreSQL), MassTransit e testes de integração com Testcontainers.

---

## Tecnologias

| Categoria | Biblioteca | Versão |
|---|---|---|
| Runtime | .NET | 10 |
| CQRS / Mediator | MediatR | 14.1 |
| Validação | FluentValidation | 12.1 |
| Mapeamento | AutoMapper | 16.1 |
| ORM | Entity Framework Core + Npgsql | 10.0 |
| Mensageria | MassTransit + RabbitMQ | 9.1 |
| Autenticação | Microsoft.AspNetCore.Authentication.JwtBearer | 10.0 |
| Documentação API | Scalar.AspNetCore | 2.x |
| Observabilidade | OpenTelemetry (OTLP) | 1.x |
| Testes unitários | xUnit + Moq | 2.x / 4.x |
| Testes de integração | xUnit + Testcontainers.PostgreSql + Respawn | 2.x / 3.x / 6.x |

---

## Arquitetura

O projeto segue **Clean Architecture** com cinco camadas, com regras estritas de dependência:

```
Domain ← Application ← Infrastructure
                      ← Contracts (independente)
                      ← API (raiz de composição)
```

### Camadas

| Projeto | Referencia | Responsabilidade |
|---|---|---|
| `Domain` | nada | Entidades, `Result<T>`, abstrações, eventos de domínio |
| `Application` | Domain | Handlers CQRS, validadores, DTOs, behaviors de pipeline |
| `Infrastructure` | Application, Domain, Contracts | EF Core, MassTransit, implementações de repositório |
| `Contracts` | nada | Eventos de integração (publicável como pacote NuGet) |
| `API` | Application, Infrastructure, Contracts | Controllers, middleware, composição de DI |

### CQRS

Cada operação vive na sua própria pasta em `Application/Transactions/Commands/<Nome>/` ou `Application/Transactions/Queries/<Nome>/`, contendo o record (command/query), seu handler e opcionalmente o validador FluentValidation.

**Endpoints disponíveis:**

| Método | Rota | Operação |
|---|---|---|
| `POST` | `/transactions` | Criar transferência (`senderUserId`, `receiverUserId`, `amount`, `description`) |
| `GET` | `/transactions/{id}` | Buscar transferência por ID (com entradas do ledger) |
| `GET` | `/transactions/user/{userId}` | Listar transferências de um usuário (paginado) |

Todos os endpoints exigem JWT Bearer (`Authorization: Bearer <token>`).

### Pipeline de behaviors (MediatR)

Registrados em ordem em `Application/DependencyInjection.cs`:

1. **`LoggingBehavior`** — registra nome da request e tempo de execução
2. **`ValidationBehavior`** — executa todos os `IValidator<TRequest>`; lança `AppValidationException` em caso de falha (nunca retorna `Result.Failure`)

`AppValidationException` é capturada pelo `GlobalExceptionHandler` e mapeada para HTTP 422 `ValidationProblemDetails`.

### Result Monad

Handlers retornam `Result<T>` (readonly struct). Use os operadores implícitos:

```csharp
return TransactionErrors.NotFound;   // Error → Result<T>
return transaction.Id;               // T → Result<T>
```

### Ledger de dupla entrada

Cada transferência criada gera automaticamente duas `LedgerEntry` dentro do agregado `Transaction.Create(...)`:

- **Debit** — lançado para `senderUserId`
- **Credit** — lançado para `receiverUserId`

As entradas são persistidas via cascade delete com a transação pai.

### Eventos de domínio vs. integração

- **Eventos de domínio** (`TransactionCreatedDomainEvent`) são publicados pelos handlers via `IEventBus` (definido no Domain).
- `MassTransitEventBus` na Infrastructure traduz para **eventos de integração** do Contracts (`TransactionCreatedEvent`) antes de publicar no RabbitMQ.

---

## Estrutura de pastas

```
src/
  TransactionsMicroservice.Domain/
    Abstractions/          # IRepository<T>, IUnitOfWork, IEventBus, ITransactionRepository
    Common/                # Result<T>, PagedList<T>, Unit
    Entities/              # Transaction, LedgerEntry
    Enums/                 # TransactionStatus, LedgerEntryType
    Errors/                # TransactionErrors
    Events/                # TransactionCreatedDomainEvent
  TransactionsMicroservice.Application/
    Common/
      Behaviors/           # LoggingBehavior, ValidationBehavior
      DTOs/                # TransferDetailsDto, TransferSummaryDto, LedgerEntryDto
      Exceptions/          # AppValidationException
    Transactions/
      Commands/            # CreateTransfer (command + handler + validator)
      Queries/             # GetTransferById, GetTransfersByUser
      Mappings/            # TransactionMappingProfile (AutoMapper)
  TransactionsMicroservice.Infrastructure/
    Messaging/             # MassTransitEventBus
    Persistence/
      Migrations/          # EF Core migrations
      Repositories/        # Repository<T>, TransactionRepository, UnitOfWork
      Configurations/      # TransactionConfiguration, LedgerEntryConfiguration
      ApplicationDbContext.cs
  TransactionsMicroservice.Contracts/
    Transactions/          # TransactionCreatedEvent
  TransactionsMicroservice.API/
    Controllers/           # TransactionsController
    Extensions/            # ControllerExtensions (Result<T> → IActionResult)
    Middleware/            # GlobalExceptionHandler

tests/
  TransactionsMicroservice.UnitTests/       # Handlers com Moq
  TransactionsMicroservice.IntegrationTests/ # Repositórios com Testcontainers (requer Docker)
```

---

## Executar localmente

**Pré-requisitos:** Docker, .NET 10 SDK

```bash
# Subir dependências (Postgres + RabbitMQ)
docker-compose up -d postgres rabbitmq

# Aplicar migrations
dotnet ef database update \
  --project src/TransactionsMicroservice.Infrastructure \
  --startup-project src/TransactionsMicroservice.API

# Rodar a API
dotnet run --project src/TransactionsMicroservice.API
```

API disponível em `http://localhost:5000`. Documentação interativa em `http://localhost:5000/scalar`.

**Ou rodar tudo com Docker:**

```bash
docker-compose up
```

---

## Testes

```bash
# Testes unitários (sem dependências externas)
dotnet test tests/TransactionsMicroservice.UnitTests/

# Testes de integração (requer Docker)
dotnet test tests/TransactionsMicroservice.IntegrationTests/
```

Os testes de integração sobem um container `postgres:17-alpine` via Testcontainers, aplicam as migrations e usam Respawn para resetar os dados entre cada teste.

---

## Configuração

Todas as chaves são obrigatórias — valores ausentes lançam `InvalidOperationException` na inicialização.

| Chave | Descrição |
|---|---|
| `ConnectionStrings:DefaultConnection` | Connection string Npgsql para o Postgres |
| `RabbitMq:Host` / `Username` / `Password` | Transporte MassTransit |
| `Jwt:Secret` / `Issuer` / `Audience` | JWT Bearer (Secret mínimo 32 chars) |
| `OpenTelemetry:Endpoint` | Endpoint OTLP (ex: `http://localhost:4317`) |

Para desenvolvimento local, os valores padrão estão em `appsettings.Development.json`. O `Jwt:Secret` deve ser substituído por um valor seguro em produção.

---

## Adicionar uma nova entidade

1. **Domain**: classe da entidade, `I<Entidade>Repository : IRepository<T>`, eventos de domínio, classe de erros estática
2. **Application**: commands/queries, DTOs, perfil AutoMapper, validadores
3. **Infrastructure**: `IEntityTypeConfiguration<T>`, `DbSet` no `ApplicationDbContext`, classe de repositório, registrar em `DependencyInjection.cs`, adicionar migration
4. **Contracts**: eventos de integração
5. **API**: controller, estender switch em `MassTransitEventBus`
6. **Tests**: testes unitários mockando `IRepository<T>`, `IUnitOfWork`, `IEventBus` via Moq
