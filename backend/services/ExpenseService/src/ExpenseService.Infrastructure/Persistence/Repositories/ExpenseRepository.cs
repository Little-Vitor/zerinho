using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ExpenseDbContext _context;

    public ExpenseRepository(ExpenseDbContext context)
    {
        _context = context;
    }

    public Task<Expense?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Expenses.FirstOrDefaultAsync(e => e.Id == id, ct);

    public Task<List<Expense>> ListByTripAsync(Guid tripId, CancellationToken ct = default) =>
        _context.Expenses.Where(e => e.TripId == tripId).OrderByDescending(e => e.ExpenseDate).ToListAsync(ct);

    public Task AddAsync(Expense expense, CancellationToken ct = default) =>
        _context.Expenses.AddAsync(expense, ct).AsTask();

    public void Update(Expense expense) => _context.Expenses.Update(expense);

    public void Remove(Expense expense) => _context.Expenses.Remove(expense);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
