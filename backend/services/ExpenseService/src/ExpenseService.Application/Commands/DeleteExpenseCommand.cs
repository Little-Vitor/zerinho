using System.Text.Json;
using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record DeleteExpenseCommand(Guid RequestingUserId, string BearerToken, Guid ExpenseId) : IRequest;

public class DeleteExpenseCommandHandler : IRequestHandler<DeleteExpenseCommand>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ITripValidationService _tripValidationService;
    private readonly IAuditLogRepository _auditLogRepository;

    public DeleteExpenseCommandHandler(
        IExpenseRepository expenseRepository,
        IExpenseParticipantRepository participantRepository,
        ITripValidationService tripValidationService,
        IAuditLogRepository auditLogRepository)
    {
        _expenseRepository = expenseRepository;
        _participantRepository = participantRepository;
        _tripValidationService = tripValidationService;
        _auditLogRepository = auditLogRepository;
    }

    public async Task Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(request.ExpenseId, cancellationToken)
            ?? throw new ExpenseNotFoundException();

        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            expense.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        if (expense.RestrictEditToCreator && expense.CreatedBy != request.RequestingUserId)
        {
            throw new NotExpenseOwnerException();
        }

        var existingParticipants = await _participantRepository.ListByExpenseAsync(expense.Id, cancellationToken);

        var oldDto = new ExpenseDto(
            expense.Id, expense.TripId, expense.Name, expense.Description, expense.Amount, expense.ExpenseDate,
            expense.Location, expense.CategoryId, expense.PaidBy, expense.CreatedBy, expense.Settled, expense.RestrictEditToCreator,
            existingParticipants.Select(p => new ExpenseParticipantDto(p.UserId, p.ShareAmount)).ToList());

        _participantRepository.RemoveRange(existingParticipants);
        await _participantRepository.SaveChangesAsync(cancellationToken);

        _expenseRepository.Remove(expense);
        await _expenseRepository.SaveChangesAsync(cancellationToken);

        var auditLog = new AuditLog(
            expense.TripId, nameof(Expense), expense.Id, AuditAction.Deleted, request.RequestingUserId,
            oldValueJson: JsonSerializer.Serialize(oldDto), newValueJson: null);
        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
        await _auditLogRepository.SaveChangesAsync(cancellationToken);
    }
}
