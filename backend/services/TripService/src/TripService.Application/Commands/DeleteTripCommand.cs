using MediatR;
using TripService.Application.Exceptions;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record DeleteTripCommand(Guid RequestingUserId, Guid TripId) : IRequest;

public class DeleteTripCommandHandler : IRequestHandler<DeleteTripCommand>
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public DeleteTripCommandHandler(ITripRepository tripRepository, ITripParticipantRepository participantRepository)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task Handle(DeleteTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var requester = await _participantRepository.GetAsync(request.TripId, request.RequestingUserId, cancellationToken);
        if (requester is null || !requester.IsAdmin)
        {
            throw new NotTripAdminException();
        }

        var participants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);
        foreach (var participant in participants)
        {
            _participantRepository.Remove(participant);
        }
        await _participantRepository.SaveChangesAsync(cancellationToken);

        _tripRepository.Remove(trip);
        await _tripRepository.SaveChangesAsync(cancellationToken);
    }
}
