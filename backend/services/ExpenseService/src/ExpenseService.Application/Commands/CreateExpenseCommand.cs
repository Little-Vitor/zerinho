using System.Text.Json;
using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record CreateExpenseCommand(
    Guid RequestingUserId,
    string BearerToken,
    Guid TripId,
    string Name,
    string? Description,
    decimal Amount,
    DateOnly ExpenseDate,
    string? Location,
    Guid CategoryId,
    Guid PaidBy,
    IReadOnlyList<Guid> ParticipantUserIds,
    bool RestrictEditToCreator) : IRequest<ExpenseDto>;

public class CreateExpenseCommandHandler : IRequestHandler<CreateExpenseCommand, ExpenseDto>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITripValidationService _tripValidationService;
    private readonly IAuditLogRepository _auditLogRepository;

    public CreateExpenseCommandHandler(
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

    public async Task<ExpenseDto> Handle(CreateExpenseCommand request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var validUserIds = tripParticipants.Select(p => p.UserId).ToHashSet();

        if (!validUserIds.Contains(request.PaidBy))
        {
            throw new InvalidExpenseParticipantsException("O pagador precisa ser um participante da viagem.");
        }

        if (request.ParticipantUserIds.Count == 0)
        {
            throw new InvalidExpenseParticipantsException("Selecione ao menos um participante para a despesa.");
        }

        if (request.ParticipantUserIds.Any(id => !validUserIds.Contains(id)))
        {
            throw new InvalidExpenseParticipantsException("Todos os participantes da despesa precisam pertencer à viagem.");
        }

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, cancellationToken)
            ?? throw new CategoryNotFoundException();

        if (category.TripId is not null && category.TripId != request.TripId)
        {
            throw new CategoryNotFoundException();
        }

        var expense = new Expense(
            request.TripId, request.Name, request.Description, request.Amount, request.ExpenseDate,
            request.Location, request.CategoryId, request.PaidBy, request.RequestingUserId, request.RestrictEditToCreator);

        await _expenseRepository.AddAsync(expense, cancellationToken);
        await _expenseRepository.SaveChangesAsync(cancellationToken);

        var shares = ExpenseSplitCalculator.SplitEqually(request.Amount, request.ParticipantUserIds.Distinct().ToList());
        var participants = shares.Select(kv => new ExpenseParticipant(expense.Id, kv.Key, kv.Value)).ToList();

        await _participantRepository.AddRangeAsync(participants, cancellationToken);
        await _participantRepository.SaveChangesAsync(cancellationToken);

        var dto = new ExpenseDto(
            expense.Id, expense.TripId, expense.Name, expense.Description, expense.Amount, expense.ExpenseDate,
            expense.Location, expense.CategoryId, expense.PaidBy, expense.CreatedBy, expense.Settled, expense.RestrictEditToCreator,
            participants.Select(p => new ExpenseParticipantDto(p.UserId, p.ShareAmount)).ToList());

        var auditLog = new AuditLog(
            expense.TripId, nameof(Expense), expense.Id, AuditAction.Created, request.RequestingUserId,
            oldValueJson: null, newValueJson: JsonSerializer.Serialize(dto));
        await _auditLogRepository.AddAsync(auditLog, cancellationToken);
        await _auditLogRepository.SaveChangesAsync(cancellationToken);

        return dto;
    }
}
