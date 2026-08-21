using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Api.Extensions;
using UserService.Application.Commands;
using UserService.Application.Queries;

namespace UserService.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record UpdateProfileRequest(string Name, string? AvatarUrl, string? PixKey);

    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetMyProfileQuery(User.GetUserId()), ct);
        return Ok(result);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new UpdateMyProfileCommand(User.GetUserId(), request.Name, request.AvatarUrl, request.PixKey), ct);
        return Ok(result);
    }

    [HttpPost("me/avatar")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> UploadAvatar(IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        var result = await _mediator.Send(new UploadMyAvatarCommand(
            User.GetUserId(), stream, file.FileName, file.ContentType, file.Length), ct);
        return Ok(result);
    }

    [HttpGet("by-email")]
    public async Task<IActionResult> GetByEmail([FromQuery] string email, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetUserByEmailQuery(email), ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("by-emails")]
    public async Task<IActionResult> GetByEmails([FromQuery] string emails, CancellationToken ct)
    {
        var emailList = (emails ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        var result = await _mediator.Send(new GetUsersByEmailsQuery(emailList), ct);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByIds([FromQuery] string ids, CancellationToken ct)
    {
        var userIds = (ids ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Guid.Parse)
            .ToList();

        var result = await _mediator.Send(new GetUsersByIdsQuery(userIds), ct);
        return Ok(result);
    }
}
