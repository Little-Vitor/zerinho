using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record MarkSettlementPaidCommand(
    Guid RequestingUserId,
    string BearerToken,
    Guid TripId,
    Guid FromUserId,
    Guid ToUserId,
    decimal Amount) : IRequest<SettlementDto>;

public class MarkSettlementPaidCommandHandler : IRequestHandler<MarkSettlementPaidCommand, SettlementDto>
{
    private readonly ISettlementPaymentRepository _settlementPaymentRepository;
    private readonly ITripValidationService _tripValidationService;

    public MarkSettlementPaidCommandHandler(
        ISettlementPaymentRepository settlementPaymentRepository,
        ITripValidationService tripValidationService)
    {
        _settlementPaymentRepository = settlementPaymentRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<SettlementDto> Handle(MarkSettlementPaidCommand request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        // Cada confirmação de pagamento gera um novo registro histórico (nunca sobrescreve o
        // anterior), para que despesas lançadas depois de um acerto gerem um saldo novo em vez
        // de reaproveitar um pagamento antigo que já zerou o saldo daquele momento.
        var payment = new SettlementPayment(request.TripId, request.FromUserId, request.ToUserId, request.Amount);
        await _settlementPaymentRepository.AddAsync(payment, cancellationToken);
        await _settlementPaymentRepository.SaveChangesAsync(cancellationToken);

        return new SettlementDto(request.FromUserId, request.ToUserId, request.Amount, true);
    }
}
