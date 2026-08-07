using ExpenseService.Domain.Entities;
using ExpenseService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace ExpenseService.Infrastructure.Persistence.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ExpenseDbContext _context;

    public AuditLogRepository(ExpenseDbContext context)
    {
        _context = context;
    }

    public Task<List<AuditLog>> ListByTripAsync(Guid tripId, CancellationToken ct = default) =>
        _context.AuditLogs.Where(a => a.TripId == tripId).OrderByDescending(a => a.CreatedAt).ToListAsync(ct);

    public Task AddAsync(AuditLog auditLog, CancellationToken ct = default) =>
        _context.AuditLogs.AddAsync(auditLog, ct).AsTask();

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
