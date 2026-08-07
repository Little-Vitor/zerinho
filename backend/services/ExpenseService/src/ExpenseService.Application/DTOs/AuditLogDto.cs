namespace ExpenseService.Application.DTOs;

public record AuditLogDto(
    Guid Id,
    string EntityType,
    Guid EntityId,
    string Action,
    Guid PerformedBy,
    string? OldValueJson,
    string? NewValueJson,
    DateTime CreatedAt);
