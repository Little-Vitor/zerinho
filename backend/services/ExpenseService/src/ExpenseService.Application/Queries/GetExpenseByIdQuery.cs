using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record GetExpenseByIdQuery(Guid RequestingUserId, string BearerToken, Guid ExpenseId) : IRequest<ExpenseDto>;

public class GetExpenseByIdQueryHandler : IRequestHandler<GetExpenseByIdQuery, ExpenseDto>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ITripValidationService _tripValidationService;

    public GetExpenseByIdQueryHandler(
        IExpenseRepository expenseRepository,
        IExpenseParticipantRepository participantRepository,
        ITripValidationService tripValidationService)
    {
        _expenseRepository = expenseRepository;
        _participantRepository = participantRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<ExpenseDto> Handle(GetExpenseByIdQuery request, CancellationToken cancellationToken)
    {
        var expense = await _expenseRepository.GetByIdAsync(request.ExpenseId, cancellationToken)
            ?? throw new ExpenseNotFoundException();

        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            expense.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var participants = await _participantRepository.ListByExpenseAsync(expense.Id, cancellationToken);

        return new ExpenseDto(
            expense.Id, expense.TripId, expense.Name, expense.Description, expense.Amount, expense.ExpenseDate,
            expense.Location, expense.CategoryId, expense.PaidBy, expense.CreatedBy, expense.Settled, expense.RestrictEditToCreator,
            participants.Select(p => new ExpenseParticipantDto(p.UserId, p.ShareAmount)).ToList());
    }
}
