using System.Net;
using AuthService.Application.Commands;
using AuthService.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    public record RegisterRequest(string Email, string Password, string Name);
    public record LoginRequest(string Email, string Password);
    public record RefreshRequest(string RefreshToken);
    public record ForgotPasswordRequest(string Email);
    public record ResetPasswordRequest(string Token, string NewPassword);

    [HttpPost("register")]
    public async Task<ActionResult<AuthResultDto>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new RegisterCommand(request.Email, request.Password, request.Name), ct);
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResultDto>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new LoginCommand(request.Email, request.Password), ct);
        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResultDto>> Refresh([FromBody] RefreshRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(new RefreshTokenCommand(request.RefreshToken), ct);
        return Ok(result);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        await _mediator.Send(new ForgotPasswordCommand(request.Email), ct);
        return NoContent();
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        await _mediator.Send(new ResetPasswordCommand(request.Token, request.NewPassword), ct);
        return NoContent();
    }

    [HttpGet("approve")]
    [AllowAnonymous]
    public async Task<ContentResult> Approve([FromQuery] string token, CancellationToken ct)
    {
        var result = await _mediator.Send(new ApproveUserCommand(token), ct);

        string html;
        if (!result.Found)
        {
            html = """
                <!doctype html>
                <html lang="pt-br"><head><meta charset="utf-8"><title>Zerinho</title></head>
                <body style="font-family: sans-serif; text-align: center; padding: 40px;">
                <h2>Link inválido ou já utilizado</h2>
                <p>Não encontramos um cadastro pendente para este link. Se o usuário já foi liberado, nenhuma ação é necessária.</p>
                </body></html>
                """;
        }
        else if (result.AlreadyApproved)
        {
            var name = WebUtility.HtmlEncode(result.Name);
            html = $"""
                <!doctype html>
                <html lang="pt-br"><head><meta charset="utf-8"><title>Zerinho</title></head>
                <body style="font-family: sans-serif; text-align: center; padding: 40px;">
                <h2>✅ Este cadastro já foi liberado</h2>
                <p>{name} já pode acessar o Zerinho fazendo login normalmente.</p>
                </body></html>
                """;
        }
        else
        {
            var name = WebUtility.HtmlEncode(result.Name);
            var email = WebUtility.HtmlEncode(result.Email);
            html = $"""
                <!doctype html>
                <html lang="pt-br"><head><meta charset="utf-8"><title>Zerinho</title></head>
                <body style="font-family: sans-serif; text-align: center; padding: 40px;">
                <h2>✅ Cadastro liberado!</h2>
                <p>{name} ({email}) já pode acessar o Zerinho fazendo login normalmente.</p>
                </body></html>
                """;
        }

        return new ContentResult
        {
            Content = html,
            ContentType = "text/html",
            StatusCode = 200,
        };
    }
}
