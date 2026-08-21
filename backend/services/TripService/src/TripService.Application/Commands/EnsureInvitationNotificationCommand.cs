using MediatR;
using TripService.Application.Exceptions;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record EnsureInvitationNotificationCommand(Guid RequestingUserId, string RequestingUserEmail, string Token) : IRequest<Unit>;

public class EnsureInvitationNotificationCommandHandler : IRequestHandler<EnsureInvitationNotificationCommand, Unit>
{
    private readonly IInvitationRepository _invitationRepository;
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;
    private readonly INotificationRepository _notificationRepository;

    public EnsureInvitationNotificationCommandHandler(
        IInvitationRepository invitationRepository,
        ITripRepository tripRepository,
        ITripParticipantRepository participantRepository,
        INotificationRepository notificationRepository)
    {
        _invitationRepository = invitationRepository;
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
        _notificationRepository = notificationRepository;
    }

    public async Task<Unit> Handle(EnsureInvitationNotificationCommand request, CancellationToken cancellationToken)
    {
        var invitation = await _invitationRepository.GetByTokenAsync(request.Token, cancellationToken)
            ?? throw new InvalidInvitationException();

        if (!string.IsNullOrWhiteSpace(invitation.Email) &&
            !string.Equals(invitation.Email, request.RequestingUserEmail.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidInvitationException();
        }

        var trip = await _tripRepository.GetByIdAsync(invitation.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var existingParticipant = await _participantRepository.GetAsync(trip.Id, request.RequestingUserId, cancellationToken);
        if (existingParticipant is not null)
        {
            // Já é participante (convite antigo/duplicado) — nada para notificar.
            return Unit.Value;
        }

        if (!invitation.IsValid)
        {
            throw new InvalidInvitationException();
        }

        var existingNotification = await _notificationRepository.GetByUserAndTokenAsync(
            request.RequestingUserId, invitation.Token, cancellationToken);
        if (existingNotification is not null)
        {
            return Unit.Value;
        }

        var notification = new Notification(request.RequestingUserId, trip.Id, trip.Name, invitation.Token);
        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
