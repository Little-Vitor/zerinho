using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record ListExpensesQuery(Guid RequestingUserId, string BearerToken, Guid TripId) : IRequest<IReadOnlyList<ExpenseDto>>;

public class ListExpensesQueryHandler : IRequestHandler<ListExpensesQuery, IReadOnlyList<ExpenseDto>>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ITripValidationService _tripValidationService;

    public ListExpensesQueryHandler(
        IExpenseRepository expenseRepository,
        IExpenseParticipantRepository participantRepository,
        ITripValidationService tripValidationService)
    {
        _expenseRepository = expenseRepository;
        _participantRepository = participantRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<IReadOnlyList<ExpenseDto>> Handle(ListExpensesQuery request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var expenses = await _expenseRepository.ListByTripAsync(request.TripId, cancellationToken);

        var result = new List<ExpenseDto>();
        foreach (var expense in expenses)
        {
            var participants = await _participantRepository.ListByExpenseAsync(expense.Id, cancellationToken);
            result.Add(new ExpenseDto(
                expense.Id, expense.TripId, expense.Name, expense.Description, expense.Amount, expense.ExpenseDate,
                expense.Location, expense.CategoryId, expense.PaidBy, expense.CreatedBy, expense.Settled, expense.RestrictEditToCreator,
                participants.Select(p => new ExpenseParticipantDto(p.UserId, p.ShareAmount)).ToList()));
        }

        return result;
    }
}
