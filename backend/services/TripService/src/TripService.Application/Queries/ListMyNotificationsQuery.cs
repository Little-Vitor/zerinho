using MediatR;
using TripService.Application.DTOs;
using TripService.Domain.Services;

namespace TripService.Application.Queries;

public record ListMyNotificationsQuery(Guid UserId) : IRequest<IReadOnlyList<NotificationDto>>;

public class ListMyNotificationsQueryHandler : IRequestHandler<ListMyNotificationsQuery, IReadOnlyList<NotificationDto>>
{
    private readonly INotificationRepository _notificationRepository;

    public ListMyNotificationsQueryHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task<IReadOnlyList<NotificationDto>> Handle(ListMyNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _notificationRepository.ListByUserAsync(request.UserId, cancellationToken);

        return notifications
            .Select(n => new NotificationDto(n.Id, n.TripId, n.TripName, n.IsRead, n.CreatedAt))
            .ToList();
    }
}
