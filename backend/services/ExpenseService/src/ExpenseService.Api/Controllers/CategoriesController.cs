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
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;

    public CategoriesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record CreateCategoryRequest(string Name, string Icon, string Color);

    [HttpGet("trips/{tripId:guid}/categories")]
    public async Task<IActionResult> ListForTrip(Guid tripId, CancellationToken ct)
    {
        var result = await _mediator.Send(new ListCategoriesQuery(tripId), ct);
        return Ok(result);
    }

    [HttpPost("trips/{tripId:guid}/categories")]
    public async Task<IActionResult> Create(Guid tripId, [FromBody] CreateCategoryRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new CreateCategoryCommand(
            User.GetUserId(), Request.GetBearerToken(), tripId, request.Name, request.Icon, request.Color), ct);
        return Ok(result);
    }
}
