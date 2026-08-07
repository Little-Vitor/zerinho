using System.Text.Json;
using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record UpdateExpenseCommand(
    Guid RequestingUserId,
    string BearerToken,
    Guid ExpenseId,
    string Name,
    string? Description,
    decimal Amount,
    DateOnly ExpenseDate,
    string? Location,
    Guid CategoryId,
    Guid PaidBy,
    IReadOnlyList<Guid> ParticipantUserIds,
    bool RestrictEditToCreator) : IRequest<ExpenseDto>;

public class UpdateExpenseCommandHandler : IRequestHandler<UpdateExpenseCommand, ExpenseDto>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITripValidationService _tripValidationService;
    private readonly IAuditLogRepository _auditLogRepository;

    public UpdateExpenseCommandHandler(
        IExpenseRepository expenseRepository,
        IExpenseParticipantRepository participantRepository,
        ICategoryRepository categoryRepository,
        ITripValidationService tripValidationService,
        IAuditLogRepository auditLogRepository)
    {
        _expenseRepository = expenseRepository;
        _participantRepository = participantRepository;
        _categoryRepository = categoryRepository;
        _tripValidationService = tripValidationService;
        _auditLogRepository = auditLogRepository;
    }

    public async Task<ExpenseDto> Handle(UpdateExpenseCommand request, CancellationToken cancellationToken)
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

        var validUserIds = tripParticipants.Select(p => p.UserId).ToHashSet();

        if (!validUserIds.Contains(request.PaidBy))
        {
            throw new InvalidExpenseParticipantsException("O pagador precisa ser um participante da viagem.");
        }

        if (request.ParticipantUserIds.Count == 0 || request.ParticipantUserIds.Any(id => !validUserIds.Contains(id)))
        {
            throw new InvalidExpenseParticipantsException("Todos os participantes da despesa precisam pertencer à viagem.");
        }

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new CategoryNotFoundException();

        if (category.TripId is not null && category.TripId != expense.TripId)
        {
            throw new CategoryNotFoundException();
        }

        var existingParticipantsBefore = await _participantRepository.ListByExpenseAsync(expense.Id, cancellationToken);
        var oldDto = new ExpenseDto(
            expense.Id, expense.TripId, expense.Name, expense.Description, expense.Amount, expense.ExpenseDate,
            expense.Location, expense.CategoryId, expense.PaidBy, expense.CreatedBy, expense.Settled, expense.RestrictEditToCreator,
            existingParticipantsBefore.Select(p => new ExpenseParticipantDto(p.UserId, p.ShareAmount)).ToList());

        expense.UpdateDetails(request.Name, request.Description, request.Amount, request.ExpenseDate, request.Location, request.CategoryId, request.PaidBy, request.RestrictEditToCreator);
        _expenseRepository.Update(expense);
        await _expenseRepository.SaveChangesAsync(cancellationToken);

        _participantRepository.RemoveRange(existingParticipantsBefore);

        var shares = ExpenseSplitCalculator.SplitEqually(request.Amount, request.ParticipantUserIds.Distinct().ToList());
        var newParticipants = shares.Select(kv => new ExpenseParticipant(expense.Id, kv.Key, kv.Value)).ToList();
        await _participantRepository.AddRangeAsync(newParticipants, cancellationToken);
        await _participantRepository.SaveChangesAsync(cancellationToken);

        var newDto = new ExpenseDto(
            expense.Id, expense.TripId, expense.Name, expense.Description, expense.Amount, expense.ExpenseDate,
            expense.Location, expense.CategoryId, expense.PaidBy, expense.CreatedBy, expense.Settled, expense.RestrictEditToCreator,
            newParticipants.Select(p => new ExpenseParticipantDto(p.UserId, p.ShareAmount)).ToList());

        var auditLog = new AuditLog(
            expense.TripId, nameof(Expense), expense.Id, AuditAction.Updated, request.RequestingUserId,
            oldValueJson: JsonSerializer.Serialize(oldDto), newValueJson: JsonSerializer.Serialize(newDto));
        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
        await _auditLogRepository.SaveChangesAsync(cancellationToken);

        return newDto;
    }
}
