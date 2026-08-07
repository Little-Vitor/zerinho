using ExpenseService.Domain.Entities;

namespace ExpenseService.Domain.Services;

public interface IExpenseRepository
{
    Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Expense>> ListByTripAsync(Guid tripId, CancellationToken ct = default);
    Task AddAsync(Expense expense, CancellationToken ct = default);
    void Update(Expense expense);
    void Remove(Expense expense);
    Task SaveChangesAsync(CancellationToken ct = default);
}
