using ExpenseService.Domain.Entities;

namespace ExpenseService.Domain.Services;

public interface ISettlementPaymentRepository
{
    Task<List<SettlementPayment>> ListByTripAsync(Guid tripId, CancellationToken ct = default);
    Task AddAsync(SettlementPayment payment, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
