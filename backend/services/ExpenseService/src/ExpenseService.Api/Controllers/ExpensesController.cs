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
public class ExpensesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ExpensesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record CreateExpenseRequest(
        string Name, string? Description, decimal Amount, DateOnly ExpenseDate,
        string? Location, Guid CategoryId, Guid PaidBy, List<Guid> ParticipantUserIds, bool RestrictEditToCreator);

    public record UpdateExpenseRequest(
        string Name, string? Description, decimal Amount, DateOnly ExpenseDate,
        string? Location, Guid CategoryId, Guid PaidBy, List<Guid> ParticipantUserIds, bool RestrictEditToCreator);

    [HttpGet("trips/{tripId:guid}/expenses")]
    public async Task<IActionResult> ListByTrip(Guid tripId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new ListExpensesQuery(User.GetUserId(), Request.GetBearerToken(), tripId), ct);
        return Ok(result);
    }

    [HttpGet("expenses/{expenseId:guid}")]
    public async Task<IActionResult> GetById(Guid expenseId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new GetExpenseByIdQuery(User.GetUserId(), Request.GetBearerToken(), expenseId), ct);
        return Ok(result);
    }

    [HttpPost("trips/{tripId:guid}/expenses")]
    public async Task<IActionResult> Create(Guid tripId, [FromBody] CreateExpenseRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateExpenseCommand(
            User.GetUserId(), Request.GetBearerToken(), tripId, request.Name, request.Description,
            request.Amount, request.ExpenseDate, request.Location, request.CategoryId, request.PaidBy,
            request.ParticipantUserIds, request.RestrictEditToCreator), ct);
        return Ok(result);
    }

    [HttpPut("expenses/{expenseId:guid}")]
    public async Task<IActionResult> Update(Guid expenseId, [FromBody] UpdateExpenseRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new UpdateExpenseCommand(
            User.GetUserId(), Request.GetBearerToken(), expenseId, request.Name, request.Description,
            request.Amount, request.ExpenseDate, request.Location, request.CategoryId, request.PaidBy,
            request.ParticipantUserIds, request.RestrictEditToCreator), ct);
        return Ok(result);
    }

    [HttpDelete("expenses/{expenseId:guid}")]
    public async Task<IActionResult> Delete(Guid expenseId, CancellationToken ct)
    {
        await _mediator.Send(new DeleteExpenseCommand(User.GetUserId(), Request.GetBearerToken(), expenseId), ct);
        return NoContent();
    }

    [HttpGet("expenses/{expenseId:guid}/attachments")]
    public async Task<IActionResult> ListAttachments(Guid expenseId, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new ListAttachmentsQuery(User.GetUserId(), Request.GetBearerToken(), expenseId), ct);
        return Ok(result);
    }

    [HttpPost("expenses/{expenseId:guid}/attachments")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadAttachment(Guid expenseId, IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadAttachmentCommand(
            User.GetUserId(), Request.GetBearerToken(), expenseId, stream, file.FileName, file.ContentType, file.Length), ct);
        return Ok(result);
    }
}
