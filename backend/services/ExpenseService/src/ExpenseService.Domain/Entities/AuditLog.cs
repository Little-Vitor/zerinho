namespace ExpenseService.Domain.Entities;

public enum AuditAction
{
    Created,
    Updated,
    Deleted,
}

public class AuditLog
{
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public string EntityType { get; private set; } = default!;
    public Guid EntityId { get; private set; }
    public AuditAction Action { get; private set; }
    public Guid PerformedBy { get; private set; }
    public string? OldValueJson { get; private set; }
    public string? NewValueJson { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private AuditLog() { }

    public AuditLog(Guid tripId, string entityType, Guid entityId, AuditAction action, Guid performedBy, string? oldValueJson, string? newValueJson)
    {
        Id = Guid.NewGuid();
        TripId = tripId;
        EntityType = entityType;
        EntityId = entityId;
        Action = action;
        PerformedBy = performedBy;
        OldValueJson = oldValueJson;
        NewValueJson = newValueJson;
        CreatedAt = DateTime.UtcNow;
    }
}
