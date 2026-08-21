using MediatR;
using TripService.Application.DTOs;
using TripService.Application.Exceptions;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record AcceptInvitationCommand(Guid RequestingUserId, string RequestingUserEmail, string Token) : IRequest<TripDto>;

public class AcceptInvitationCommandHandler : IRequestHandler<AcceptInvitationCommand, TripDto>
{
    private readonly IInvitationRepository _invitationRepository;
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public AcceptInvitationCommandHandler(
        IInvitationRepository invitationRepository,
        ITripRepository tripRepository,
        ITripParticipantRepository participantRepository)
    {
        _invitationRepository = invitationRepository;
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task<TripDto> Handle(AcceptInvitationCommand request, CancellationToken cancellationToken)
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
            // Convite já aceito por este mesmo usuário anteriormente (ex.: chamada duplicada/race) — idempotente.
            var existingTripParticipants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);
            return new TripDto(
                trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
                trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
                existingTripParticipants.Select(p => new ParticipantDto(p.UserId, p.Role.ToString(), p.JoinedAt)).ToList());
        }

        if (!invitation.IsValid)
        {
            throw new InvalidInvitationException();
        }

        var participant = new TripParticipant(trip.Id, request.RequestingUserId, TripRole.Member);
        await _participantRepository.AddAsync(participant, cancellationToken);
        await _participantRepository.SaveChangesAsync(cancellationToken);

        invitation.Accept();
        _invitationRepository.Update(invitation);
        await _invitationRepository.SaveChangesAsync(cancellationToken);

        var participants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);

        return new TripDto(
            trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
            trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
            participants.Select(p => new ParticipantDto(p.UserId, p.Role.ToString(), p.JoinedAt)).ToList());
    }
}
