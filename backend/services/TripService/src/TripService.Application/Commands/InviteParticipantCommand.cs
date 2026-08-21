using MediatR;
using TripService.Application.DTOs;
using TripService.Application.Exceptions;
using TripService.Application.Interfaces;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record InviteParticipantCommand(Guid RequestingUserId, string RequestingUserEmail, string BearerToken, Guid TripId, string? Email) : IRequest<InvitationDto>;

public class InviteParticipantCommandHandler : IRequestHandler<InviteParticipantCommand, InvitationDto>
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;
    private readonly IInvitationRepository _invitationRepository;
    private readonly INotificationRepository _notificationRepository;
    private readonly IInvitationTokenGenerator _tokenGenerator;
    private readonly IIntegrationEventPublisher _eventPublisher;
    private readonly IUserLookupService _userLookupService;

    private static readonly TimeSpan InvitationLifetime = TimeSpan.FromDays(7);

    public InviteParticipantCommandHandler(
        ITripRepository tripRepository,
        ITripParticipantRepository participantRepository,
        IInvitationRepository invitationRepository,
        INotificationRepository notificationRepository,
        IInvitationTokenGenerator tokenGenerator,
        IIntegrationEventPublisher eventPublisher,
        IUserLookupService userLookupService)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
        _invitationRepository = invitationRepository;
        _notificationRepository = notificationRepository;
        _tokenGenerator = tokenGenerator;
        _eventPublisher = eventPublisher;
        _userLookupService = userLookupService;
    }

    public async Task<InvitationDto> Handle(InviteParticipantCommand request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var requester = await _participantRepository.GetAsync(request.TripId, request.RequestingUserId, cancellationToken);
        if (requester is null || !requester.IsAdmin)
        {
            throw new NotTripAdminException();
        }

        var hasEmail = !string.IsNullOrWhiteSpace(request.Email);
        Guid? invitedUserId = null;

        if (hasEmail)
        {
            if (string.Equals(request.Email!.Trim(), request.RequestingUserEmail.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new SelfInvitationException();
            }

            var existingParticipants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);
            invitedUserId = await _userLookupService.FindUserIdByEmailAsync(request.Email!, request.BearerToken, cancellationToken);
            if (invitedUserId is Guid alreadyUserId && existingParticipants.Any(p => p.UserId == alreadyUserId))
            {
                throw new AlreadyParticipantException();
            }
        }

        var invitation = new Invitation(trip.Id, request.Email, _tokenGenerator.Generate(), InvitationLifetime, request.RequestingUserId);
        await _invitationRepository.AddAsync(invitation, cancellationToken);
        await _invitationRepository.SaveChangesAsync(cancellationToken);

        if (hasEmail)
        {
            await _eventPublisher.PublishParticipantInvitedAsync(
                new ParticipantInvitedEvent(trip.Id, trip.Name, invitation.Email!, invitation.Token),
                cancellationToken);

            if (invitedUserId is Guid userId)
            {
                var notification = new Notification(userId, trip.Id, trip.Name, invitation.Token);
                await _notificationRepository.AddAsync(notification, cancellationToken);
                await _notificationRepository.SaveChangesAsync(cancellationToken);
            }
        }

        return new InvitationDto(invitation.Id, invitation.Email, invitation.Status.ToString(), invitation.ExpiresAt, invitation.Token);
    }
}
