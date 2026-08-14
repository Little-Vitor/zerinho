using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Commands;

public record ConfirmSettlementPaymentCommand(
    Guid RequestingUserId,
    Guid TripId,
    Guid SettlementPaymentId) : IRequest<PendingConfirmationDto>;

public class ConfirmSettlementPaymentCommandHandler : IRequestHandler<ConfirmSettlementPaymentCommand, PendingConfirmationDto>
{
    private readonly ISettlementPaymentRepository _settlementPaymentRepository;

    public ConfirmSettlementPaymentCommandHandler(ISettlementPaymentRepository settlementPaymentRepository)
    {
        _settlementPaymentRepository = settlementPaymentRepository;
    }

    public async Task<PendingConfirmationDto> Handle(ConfirmSettlementPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await _settlementPaymentRepository.GetByIdAsync(request.SettlementPaymentId, cancellationToken)
            ?? throw new SettlementPaymentNotFoundException();

        if (payment.TripId != request.TripId)
        {
            throw new SettlementPaymentNotFoundException();
        }

        if (payment.ToUserId != request.RequestingUserId)
        {
            throw new NotSettlementReceiverException();
        }

        payment.Confirm();
        _settlementPaymentRepository.Update(payment);
        await _settlementPaymentRepository.SaveChangesAsync(cancellationToken);

        return new PendingConfirmationDto(payment.Id, payment.FromUserId, payment.ToUserId, payment.Amount, payment.PaidAt);
    }
}
