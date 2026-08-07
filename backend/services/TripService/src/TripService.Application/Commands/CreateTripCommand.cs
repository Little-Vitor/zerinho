using MediatR;
using TripService.Application.DTOs;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record CreateTripCommand(
    Guid RequestingUserId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string Currency) : IRequest<TripDto>;

public class CreateTripCommandHandler : IRequestHandler<CreateTripCommand, TripDto>
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public CreateTripCommandHandler(ITripRepository tripRepository, ITripParticipantRepository participantRepository)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task<TripDto> Handle(CreateTripCommand request, CancellationToken cancellationToken)
    {
        var trip = new Trip(request.Name, request.Description, request.StartDate, request.EndDate, request.Currency, request.RequestingUserId);
        await _tripRepository.AddAsync(trip, cancellationToken);
        await _tripRepository.SaveChangesAsync(cancellationToken);

        var adminParticipant = new TripParticipant(trip.Id, request.RequestingUserId, TripRole.Admin);
        await _participantRepository.AddAsync(adminParticipant, cancellationToken);
        await _participantRepository.SaveChangesAsync(cancellationToken);

        return new TripDto(
            trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
            trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
            [new ParticipantDto(adminParticipant.UserId, adminParticipant.Role.ToString(), adminParticipant.JoinedAt)]);
    }
}
