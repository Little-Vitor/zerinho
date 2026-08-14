using System.Net;
using System.Text.Json;
using ExpenseService.Application.Commands;
using ExpenseService.Application.Exceptions;
using FluentValidation;

namespace ExpenseService.Api.Middleware;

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
            ExpenseNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            CategoryNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            NotTripParticipantException => (HttpStatusCode.Forbidden, exception.Message),
            NotExpenseOwnerException => (HttpStatusCode.Forbidden, exception.Message),
            InvalidExpenseParticipantsException => (HttpStatusCode.BadRequest, exception.Message),
            InvalidAttachmentException => (HttpStatusCode.BadRequest, exception.Message),
            TripServiceUnavailableException => (HttpStatusCode.ServiceUnavailable, exception.Message),
            SettlementPaymentNotFoundException => (HttpStatusCode.NotFound, exception.Message),
            NotSettlementReceiverException => (HttpStatusCode.Forbidden, exception.Message),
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
