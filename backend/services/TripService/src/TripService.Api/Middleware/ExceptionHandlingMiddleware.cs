using System.Net;
using System.Text.Json;
using FluentValidation;
using TripService.Application.Commands;
using TripService.Application.Exceptions;

namespace TripService.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            ValidationException validationEx => (HttpStatusCode.BadRequest, string.Join("; ", validationEx.Errors.Select(e => e.ErrorMessage))),
            TripNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            ParticipantNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            NotTripParticipantException => (HttpStatusCode.Forbidden, exception.Message),
            NotTripAdminException => (HttpStatusCode.Forbidden, exception.Message),
            CannotRemoveLastAdminException => (HttpStatusCode.Conflict, exception.Message),
            InvalidInvitationException => (HttpStatusCode.BadRequest, exception.Message),
            AlreadyParticipantException => (HttpStatusCode.Conflict, exception.Message),
            SelfInvitationException => (HttpStatusCode.BadRequest, exception.Message),
            NotificationNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            InvalidTripImageException => (HttpStatusCode.BadRequest, exception.Message),
            _ => (HttpStatusCode.InternalServerError, "Ocorreu um erro inesperado."),
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Erro não tratado ao processar requisição");
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = JsonSerializer.Serialize(new { error = message });
        await context.Response.WriteAsync(payload);
    }
}
