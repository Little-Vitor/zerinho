using MediatR;
using TripService.Application.DTOs;
using TripService.Application.Exceptions;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record AcceptNotificationCommand(Guid RequestingUserId, string RequestingUserEmail, Guid NotificationId) : IRequest<TripDto>;

public class AcceptNotificationCommandHandler : IRequestHandler<AcceptNotificationCommand, TripDto>
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IInvitationRepository _invitationRepository;
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public AcceptNotificationCommandHandler(
        INotificationRepository notificationRepository,
        IInvitationRepository invitationRepository,
        ITripRepository tripRepository,
        ITripParticipantRepository participantRepository)
    {
        _notificationRepository = notificationRepository;
        _invitationRepository = invitationRepository;
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task<TripDto> Handle(AcceptNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notificationRepository.GetByIdAsync(request.NotificationId, cancellationToken)
            ?? throw new NotificationNotFoundException();

        if (notification.UserId != request.RequestingUserId)
        {
            throw new NotificationNotFoundException();
        }

        var invitation = await _invitationRepository.GetByTokenAsync(notification.InvitationToken, cancellationToken)
            ?? throw new InvalidInvitationException();

        var emailMismatch = !string.IsNullOrWhiteSpace(invitation.Email) &&
            !string.Equals(invitation.Email, request.RequestingUserEmail.Trim(), StringComparison.OrdinalIgnoreCase);
        if (!invitation.IsValid || emailMismatch)
        {
            throw new InvalidInvitationException();
        }

        var trip = await _tripRepository.GetByIdAsync(invitation.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var existingParticipant = await _participantRepository.GetAsync(trip.Id, request.RequestingUserId, cancellationToken);
        if (existingParticipant is null)
        {
            var participant = new TripParticipant(trip.Id, request.RequestingUserId, TripRole.Member);
            await _participantRepository.AddAsync(participant, cancellationToken);
            await _participantRepository.SaveChangesAsync(cancellationToken);

            invitation.Accept();
            _invitationRepository.Update(invitation);
            await _invitationRepository.SaveChangesAsync(cancellationToken);
        }

        notification.MarkAsRead();
        _notificationRepository.Update(notification);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        var participants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);

        return new TripDto(
            trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
            trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
            participants.Select(p => new ParticipantDto(p.UserId, p.Role.ToString(), p.JoinedAt)).ToList());
    }
}
