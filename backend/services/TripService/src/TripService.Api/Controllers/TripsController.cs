using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TripService.Api.Extensions;
using TripService.Application.Commands;
using TripService.Application.Queries;

namespace TripService.Api.Controllers;

[ApiController]
[Route("api/trips")]
[Authorize]
public class TripsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TripsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record CreateTripRequest(string Name, string? Description, DateOnly? StartDate, DateOnly? EndDate, string Currency);
    public record UpdateTripRequest(string Name, string? Description, DateOnly? StartDate, DateOnly? EndDate, string? CoverImageUrl, string Currency);
    public record InviteParticipantRequest(string? Email);
    public record AcceptInvitationRequest(string Token);

    [HttpGet]
    public async Task<IActionResult> ListMyTrips(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListMyTripsQuery(User.GetUserId()), ct);
        return Ok(result);
    }

    [HttpGet("{tripId:guid}")]
    public async Task<IActionResult> GetById(Guid tripId, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetTripByIdQuery(User.GetUserId(), tripId), ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTripRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateTripCommand(User.GetUserId(), request.Name, request.Description, request.StartDate, request.EndDate, request.Currency), ct);
        return Ok(result);
    }

    [HttpPut("{tripId:guid}")]
    public async Task<IActionResult> Update(Guid tripId, [FromBody] UpdateTripRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new UpdateTripCommand(User.GetUserId(), tripId, request.Name, request.Description, request.StartDate, request.EndDate, request.CoverImageUrl, request.Currency), ct);
        return Ok(result);
    }

    [HttpDelete("{tripId:guid}")]
    public async Task<IActionResult> Delete(Guid tripId, CancellationToken ct)
    {
        await _mediator.Send(new DeleteTripCommand(User.GetUserId(), tripId), ct);
        return NoContent();
    }

    [HttpPost("{tripId:guid}/image")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(Guid tripId, IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadTripImageCommand(
            User.GetUserId(), tripId, stream, file.FileName, file.ContentType, file.Length), ct);
        return Ok(result);
    }

    [HttpPost("{tripId:guid}/invitations")]
    public async Task<IActionResult> InviteParticipant(Guid tripId, [FromBody] InviteParticipantRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new InviteParticipantCommand(User.GetUserId(), User.GetEmail(), Request.GetBearerToken(), tripId, request.Email), ct);
        return Ok(result);
    }

    [HttpPost("invitations/accept")]
    public async Task<IActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new AcceptInvitationCommand(User.GetUserId(), User.GetEmail(), request.Token), ct);
        return Ok(result);
    }

    [HttpGet("invitations/recent")]
    public async Task<IActionResult> GetRecentInvitees(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListRecentInviteesQuery(User.GetUserId()), ct);
        return Ok(result);
    }

    [HttpPost("invitations/notify")]
    public async Task<IActionResult> NotifyInvitation([FromBody] AcceptInvitationRequest request, CancellationToken ct)
    {
        await _mediator.Send(new EnsureInvitationNotificationCommand(User.GetUserId(), User.GetEmail(), request.Token), ct);
        return NoContent();
    }

    [HttpDelete("{tripId:guid}/participants/{participantUserId:guid}")]
    public async Task<IActionResult> RemoveParticipant(Guid tripId, Guid participantUserId, CancellationToken ct)
    {
        await _mediator.Send(new RemoveParticipantCommand(User.GetUserId(), tripId, participantUserId), ct);
        return NoContent();
    }
}
