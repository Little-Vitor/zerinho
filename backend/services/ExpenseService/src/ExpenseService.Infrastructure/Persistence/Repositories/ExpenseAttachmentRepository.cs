using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence.Repositories;

public class ExpenseAttachmentRepository : IExpenseAttachmentRepository
{
    private readonly ExpenseDbContext _context;

    public ExpenseAttachmentRepository(ExpenseDbContext context)
    {
        _context = context;
    }

    public Task<List<ExpenseAttachment>> ListByExpenseAsync(Guid expenseId, CancellationToken ct = default) =>
        _context.ExpenseAttachments.Where(a => a.ExpenseId == expenseId).ToListAsync(ct);

    public Task AddAsync(ExpenseAttachment attachment, CancellationToken ct = default) =>
        _context.ExpenseAttachments.AddAsync(attachment, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
