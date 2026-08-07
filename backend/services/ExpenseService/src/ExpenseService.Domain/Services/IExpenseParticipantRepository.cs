using ExpenseService.Domain.Entities;

namespace ExpenseService.Domain.Services;

public interface IExpenseParticipantRepository
{
    Task<List<ExpenseParticipant>> ListByExpenseAsync(Guid expenseId, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<ExpenseParticipant> participants, CancellationToken ct = default);
    void RemoveRange(IEnumerable<ExpenseParticipant> participants);
    Task SaveChangesAsync(CancellationToken ct = default);
}
