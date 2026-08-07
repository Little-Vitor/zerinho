using MediatR;
using TripService.Application.Exceptions;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record DismissNotificationCommand(Guid RequestingUserId, Guid NotificationId) : IRequest;

public class DismissNotificationCommandHandler : IRequestHandler<DismissNotificationCommand>
{
    private readonly INotificationRepository _notificationRepository;

    public DismissNotificationCommandHandler(INotificationRepository notificationRepository)
    {
        _notificationRepository = notificationRepository;
    }

    public async Task Handle(DismissNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notificationRepository.GetByIdAsync(request.NotificationId, cancellationToken)
            ?? throw new NotificationNotFoundException();

        if (notification.UserId != request.RequestingUserId)
        {
            throw new NotificationNotFoundException();
        }

        notification.MarkAsRead();
        _notificationRepository.Update(notification);
        await _notificationRepository.SaveChangesAsync(cancellationToken);
    }
}
