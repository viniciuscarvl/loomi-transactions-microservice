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
