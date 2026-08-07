using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TripService.Api.Extensions;
using TripService.Application.Commands;
using TripService.Application.Queries;

namespace TripService.Api.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> ListMine(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListMyNotificationsQuery(User.GetUserId()), ct);
        return Ok(result);
    }

    [HttpPost("{notificationId:guid}/accept")]
    public async Task<IActionResult> Accept(Guid notificationId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new AcceptNotificationCommand(User.GetUserId(), User.GetEmail(), notificationId), ct);
        return Ok(result);
    }

    [HttpPost("{notificationId:guid}/dismiss")]
    public async Task<IActionResult> Dismiss(Guid notificationId, CancellationToken ct)
    {
        await _mediator.Send(new DismissNotificationCommand(User.GetUserId(), notificationId), ct);
        return NoContent();
    }
}
