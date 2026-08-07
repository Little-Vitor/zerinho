using ExpenseService.Domain.Entities;

namespace ExpenseService.Domain.Services;

public interface IAuditLogRepository
{
    Task<List<AuditLog>> ListByTripAsync(Guid tripId, CancellationToken ct = default);
    Task AddAsync(AuditLog auditLog, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
