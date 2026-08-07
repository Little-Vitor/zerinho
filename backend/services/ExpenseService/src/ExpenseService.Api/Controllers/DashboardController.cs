using ExpenseService.Api.Extensions;
using ExpenseService.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseService.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IMediator _mediator;

    public DashboardController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("trips/{tripId:guid}/dashboard")]
    public async Task<IActionResult> GetTripDashboard(Guid tripId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new GetTripDashboardQuery(User.GetUserId(), Request.GetBearerToken(), tripId), ct);
        return Ok(result);
    }

    [HttpGet("trips/{tripId:guid}/audit-logs")]
    public async Task<IActionResult> GetAuditLogs(Guid tripId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new ListAuditLogsQuery(User.GetUserId(), Request.GetBearerToken(), tripId), ct);
        return Ok(result);
    }
}
