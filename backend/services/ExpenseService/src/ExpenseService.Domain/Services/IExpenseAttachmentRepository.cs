using ExpenseService.Domain.Entities;

namespace ExpenseService.Domain.Services;

public interface IExpenseAttachmentRepository
{
    Task<List<ExpenseAttachment>> ListByExpenseAsync(Guid expenseId, CancellationToken ct = default);
    Task AddAsync(ExpenseAttachment attachment, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
