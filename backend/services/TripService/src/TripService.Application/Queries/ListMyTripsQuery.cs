using MediatR;
using TripService.Application.DTOs;
using TripService.Domain.Services;

namespace TripService.Application.Queries;

public record ListMyTripsQuery(Guid RequestingUserId) : IRequest<IReadOnlyList<TripSummaryDto>>;

public class ListMyTripsQueryHandler : IRequestHandler<ListMyTripsQuery, IReadOnlyList<TripSummaryDto>>
{
    private readonly ITripParticipantRepository _participantRepository;
    private readonly ITripRepository _tripRepository;

    public ListMyTripsQueryHandler(ITripParticipantRepository participantRepository, ITripRepository tripRepository)
    {
        _participantRepository = participantRepository;
        _tripRepository = tripRepository;
    }

    public async Task<IReadOnlyList<TripSummaryDto>> Handle(ListMyTripsQuery request, CancellationToken cancellationToken)
    {
        var myParticipations = await _participantRepository.ListByUserAsync(request.RequestingUserId, cancellationToken);

        var result = new List<TripSummaryDto>();
        foreach (var participation in myParticipations)
        {
            var trip = await _tripRepository.GetByIdAsync(participation.TripId, cancellationToken);
            if (trip is null)
            {
                continue;
            }

            var participantCount = (await _participantRepository.ListByTripAsync(trip.Id, cancellationToken)).Count;
            result.Add(new TripSummaryDto(trip.Id, trip.Name, trip.StartDate, trip.EndDate, trip.CoverImageUrl, trip.Currency, trip.Archived, participantCount));
        }

        return result;
    }
}
