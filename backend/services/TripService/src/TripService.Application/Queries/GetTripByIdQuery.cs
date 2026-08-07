using MediatR;
using TripService.Application.DTOs;
using TripService.Application.Exceptions;
using TripService.Domain.Services;

namespace TripService.Application.Queries;

public record GetTripByIdQuery(Guid RequestingUserId, Guid TripId) : IRequest<TripDto>;

public class GetTripByIdQueryHandler : IRequestHandler<GetTripByIdQuery, TripDto>
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public GetTripByIdQueryHandler(ITripRepository tripRepository, ITripParticipantRepository participantRepository)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task<TripDto> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var requester = await _participantRepository.GetAsync(request.TripId, request.RequestingUserId, cancellationToken)
            ?? throw new NotTripParticipantException();

        var participants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);

        return new TripDto(
            trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
            trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
            participants.Select(p => new ParticipantDto(p.UserId, p.Role.ToString(), p.JoinedAt)).ToList());
    }
}
