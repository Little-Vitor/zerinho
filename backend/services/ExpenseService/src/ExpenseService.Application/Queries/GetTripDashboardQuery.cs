using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record GetTripDashboardQuery(Guid RequestingUserId, string BearerToken, Guid TripId) : IRequest<DashboardDto>;

public class GetTripDashboardQueryHandler : IRequestHandler<GetTripDashboardQuery, DashboardDto>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITripValidationService _tripValidationService;

    public GetTripDashboardQueryHandler(
        IExpenseRepository expenseRepository,
        IExpenseParticipantRepository participantRepository,
        ICategoryRepository categoryRepository,
        ITripValidationService tripValidationService)
    {
        _expenseRepository = expenseRepository;
        _participantRepository = participantRepository;
        _categoryRepository = categoryRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<DashboardDto> Handle(GetTripDashboardQuery request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var expenses = await _expenseRepository.ListByTripAsync(request.TripId, cancellationToken);
        var categories = await _categoryRepository.ListAvailableForTripAsync(request.TripId, cancellationToken);
        var categoryNames = categories.ToDictionary(c => c.Id, c => c.Name);

        var totalPaid = tripParticipants.ToDictionary(p => p.UserId, _ => 0m);
        var totalOwed = tripParticipants.ToDictionary(p => p.UserId, _ => 0m);
        var totalByCategory = new Dictionary<Guid, decimal>();
        var dailyTotals = new Dictionary<DateOnly, decimal>();
        decimal totalAmount = 0;

        foreach (var expense in expenses)
        {
            totalAmount += expense.Amount;

            totalPaid.TryAdd(expense.PaidBy, 0m);
            totalPaid[expense.PaidBy] += expense.Amount;

            totalByCategory.TryAdd(expense.CategoryId, 0m);
            totalByCategory[expense.CategoryId] += expense.Amount;

            dailyTotals.TryAdd(expense.ExpenseDate, 0m);
            dailyTotals[expense.ExpenseDate] += expense.Amount;

            var participants = await _participantRepository.ListByExpenseAsync(expense.Id, cancellationToken);
            foreach (var participant in participants)
            {
                totalOwed.TryAdd(participant.UserId, 0m);
                totalOwed[participant.UserId] += participant.ShareAmount;
            }
        }

        var participantTotals = tripParticipants
            .Select(p => new ParticipantTotalDto(p.UserId, totalPaid.GetValueOrDefault(p.UserId), totalOwed.GetValueOrDefault(p.UserId)))
            .ToList();

        var ranking = participantTotals.OrderByDescending(p => p.TotalPaid).ToList();

        var categoryTotals = totalByCategory
            .Select(kv => new CategoryTotalDto(kv.Key, categoryNames.GetValueOrDefault(kv.Key, "Categoria removida"), kv.Value))
            .OrderByDescending(c => c.Total)
            .ToList();

        var dailyTotalsList = dailyTotals
            .Select(kv => new DailyTotalDto(kv.Key, kv.Value))
            .OrderBy(d => d.Date)
            .ToList();

        var averagePerParticipant = tripParticipants.Count > 0 ? totalAmount / tripParticipants.Count : 0m;

        return new DashboardDto(totalAmount, averagePerParticipant, participantTotals, ranking, categoryTotals, dailyTotalsList);
    }
}
