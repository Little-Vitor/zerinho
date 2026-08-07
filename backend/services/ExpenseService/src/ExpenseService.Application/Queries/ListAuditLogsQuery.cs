using ExpenseService.Application.DTOs;
using ExpenseService.Application.Exceptions;
using ExpenseService.Application.Interfaces;
using ExpenseService.Domain.Services;
using MediatR;

namespace ExpenseService.Application.Queries;

public record ListAuditLogsQuery(Guid RequestingUserId, string BearerToken, Guid TripId) : IRequest<IReadOnlyList<AuditLogDto>>;

public class ListAuditLogsQueryHandler : IRequestHandler<ListAuditLogsQuery, IReadOnlyList<AuditLogDto>>
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ITripValidationService _tripValidationService;

    public ListAuditLogsQueryHandler(IAuditLogRepository auditLogRepository, ITripValidationService tripValidationService)
    {
        _auditLogRepository = auditLogRepository;
        _tripValidationService = tripValidationService;
    }

    public async Task<IReadOnlyList<AuditLogDto>> Handle(ListAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var tripParticipants = await _tripValidationService.GetTripParticipantsAsync(
            request.TripId, request.BearerToken, cancellationToken);

        if (!tripParticipants.Any(p => p.UserId == request.RequestingUserId))
        {
            throw new NotTripParticipantException();
        }

        var logs = await _auditLogRepository.ListByTripAsync(request.TripId, cancellationToken);

        return logs
            .Select(l => new AuditLogDto(l.Id, l.EntityType, l.EntityId, l.Action.ToString(), l.PerformedBy, l.OldValueJson, l.NewValueJson, l.CreatedAt))
            .ToList();
    }
}
