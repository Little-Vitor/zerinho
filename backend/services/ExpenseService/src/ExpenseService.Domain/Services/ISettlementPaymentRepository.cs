using ExpenseService.Domain.Entities;

namespace ExpenseService.Domain.Services;

public interface ISettlementPaymentRepository
{
    Task<List<SettlementPayment>> ListByTripAsync(Guid tripId, CancellationToken ct = default);
    Task<SettlementPayment?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(SettlementPayment payment, CancellationToken ct = default);
    void Update(SettlementPayment payment);
    Task SaveChangesAsync(CancellationToken ct = default);
}
