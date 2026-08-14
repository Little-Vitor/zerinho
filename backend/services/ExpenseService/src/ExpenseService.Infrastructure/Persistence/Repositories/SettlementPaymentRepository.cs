using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence.Repositories;

public class SettlementPaymentRepository : ISettlementPaymentRepository
{
    private readonly ExpenseDbContext _context;

    public SettlementPaymentRepository(ExpenseDbContext context)
    {
        _context = context;
    }

    public Task<List<SettlementPayment>> ListByTripAsync(Guid tripId, CancellationToken ct = default) =>
        _context.SettlementPayments.Where(s => s.TripId == tripId).ToListAsync(ct);

    public Task<SettlementPayment?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.SettlementPayments.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task AddAsync(SettlementPayment payment, CancellationToken ct = default) =>
        _context.SettlementPayments.AddAsync(payment, ct).AsTask();

    public void Update(SettlementPayment payment) => _context.SettlementPayments.Update(payment);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
