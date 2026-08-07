using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence.Repositories;

public class ExpenseParticipantRepository : IExpenseParticipantRepository
{
    private readonly ExpenseDbContext _context;

    public ExpenseParticipantRepository(ExpenseDbContext context)
    {
        _context = context;
    }

    public Task<List<ExpenseParticipant>> ListByExpenseAsync(Guid expenseId, CancellationToken ct = default) =>
        _context.ExpenseParticipants.Where(p => p.ExpenseId == expenseId).ToListAsync(ct);

    public Task AddRangeAsync(IEnumerable<ExpenseParticipant> participants, CancellationToken ct = default) =>
        _context.ExpenseParticipants.AddRangeAsync(participants, ct);

    public void RemoveRange(IEnumerable<ExpenseParticipant> participants) =>
        _context.ExpenseParticipants.RemoveRange(participants);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
