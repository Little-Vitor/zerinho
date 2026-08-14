using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record GetTripSettlementsQuery(Guid RequestingUserId, string BearerToken, Guid TripId) : IRequest<SettlementsResultDto>;

public class GetTripSettlementsQueryHandler : IRequestHandler<GetTripSettlementsQuery, SettlementsResultDto>
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly IExpenseParticipantRepository _participantRepository;
    private readonly ISettlementPaymentRepository _settlementPaymentRepository;
    private readonly ITripValidationService _tripValidationService;

    public GetTripSettlementsQueryHandler(
        IExpenseRepository expenseRepository,
        IExpenseParticipantRepository participantRepository,
        ISettlementPaymentRepository settlementPaymentRepository,
        ITripValidationService tripValidationService)
    {
        _expenseRepository = expenseRepository;
        _participantRepository = participantRepository;
        _settlementPaymentRepository = settlementPaymentRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<SettlementsResultDto> Handle(GetTripSettlementsQuery request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var expenses = await _expenseRepository.ListByTripAsync(request.TripId, cancellationToken);

        var balances = tripParticipants.ToDictionary(p => p.UserId, _ => 0m);

        foreach (var expense in expenses)
        {
            balances.TryAdd(expense.PaidBy, 0m);
            balances[expense.PaidBy] += expense.Amount;

            var participants = await _participantRepository.ListByExpenseAsync(expense.Id, cancellationToken);
            foreach (var participant in participants)
            {
                balances.TryAdd(participant.UserId, 0m);
                balances[participant.UserId] -= participant.ShareAmount;
            }
        }

        // Pagamentos já marcados como "pago" abatem o saldo pendente — assim, novas despesas
        // lançadas depois de um acerto geram um saldo novo em vez de reaproveitar o histórico
        // (que fica preservado em settlement_payments) para zerar contas que já foram pagas.
        var payments = await _settlementPaymentRepository.ListByTripAsync(request.TripId, cancellationToken);
        foreach (var payment in payments)
        {
            balances.TryAdd(payment.FromUserId, 0m);
            balances.TryAdd(payment.ToUserId, 0m);
            balances[payment.FromUserId] += payment.Amount;
            balances[payment.ToUserId] -= payment.Amount;
        }

        var transfers = SettlementCalculator.Calculate(balances);

        var pendingConfirmations = payments
            .Where(p => !p.Confirmed)
            .Select(p => new PendingConfirmationDto(p.Id, p.FromUserId, p.ToUserId, p.Amount, p.PaidAt))
            .ToList();

        return new SettlementsResultDto(
            transfers.Select(t => new SettlementDto(t.FromUserId, t.ToUserId, t.Amount, false)).ToList(),
            pendingConfirmations);
    }
}
