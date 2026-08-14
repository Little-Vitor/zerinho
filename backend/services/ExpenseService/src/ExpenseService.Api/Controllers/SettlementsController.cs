using ExpenseService.Api.Extensions;
using ExpenseService.Application.Commands;
using ExpenseService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseService.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class SettlementsController : ControllerBase
{
    private readonly IMediator _mediator;

    public SettlementsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record MarkPaidRequest(Guid FromUserId, Guid ToUserId, decimal Amount);

    [HttpGet("trips/{tripId:guid}/settlements")]
    public async Task<IActionResult> GetTripSettlements(Guid tripId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new GetTripSettlementsQuery(User.GetUserId(), Request.GetBearerToken(), tripId), ct);
        return Ok(result);
    }

    [HttpPost("trips/{tripId:guid}/settlements/mark-paid")]
    public async Task<IActionResult> MarkPaid(Guid tripId, [FromBody] MarkPaidRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new MarkSettlementPaidCommand(
            User.GetUserId(), Request.GetBearerToken(), tripId, request.FromUserId, request.ToUserId, request.Amount), ct);
        return Ok(result);
    }

    [HttpPost("trips/{tripId:guid}/settlements/{settlementPaymentId:guid}/confirm")]
    public async Task<IActionResult> ConfirmPayment(Guid tripId, Guid settlementPaymentId, CancellationToken ct)
    {
        var result = await _mediator.Send(new ConfirmSettlementPaymentCommand(User.GetUserId(), tripId, settlementPaymentId), ct);
        return Ok(result);
    }
}
