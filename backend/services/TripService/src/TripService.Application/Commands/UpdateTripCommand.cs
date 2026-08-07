using MediatR;
using TripService.Application.DTOs;
using TripService.Application.Exceptions;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record UpdateTripCommand(
    Guid RequestingUserId,
    Guid TripId,
    string Name,
    string? Description,
    DateOnly? StartDate,
    DateOnly? EndDate,
    string? CoverImageUrl,
    string Currency) : IRequest<TripDto>;

public class UpdateTripCommandHandler : IRequestHandler<UpdateTripCommand, TripDto>
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public UpdateTripCommandHandler(ITripRepository tripRepository, ITripParticipantRepository participantRepository)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task<TripDto> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
    {
        var trip = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var requester = await _participantRepository.GetAsync(request.TripId, request.RequestingUserId, cancellationToken);
        if (requester is null || !requester.IsAdmin)
        {
            throw new NotTripAdminException();
        }

        trip.UpdateDetails(request.Name, request.Description, request.StartDate, request.EndDate, request.CoverImageUrl, request.Currency);
        _tripRepository.Update(trip);
        await _tripRepository.SaveChangesAsync(cancellationToken);

        var participants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);

        return new TripDto(
            trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
            trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
            participants.Select(p => new ParticipantDto(p.UserId, p.Role.ToString(), p.JoinedAt)).ToList());
    }
}
