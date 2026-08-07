using MediatR;
using TripService.Application.Exceptions;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record RemoveParticipantCommand(Guid RequestingUserId, Guid TripId, Guid ParticipantUserId) : IRequest;

public class RemoveParticipantCommandHandler : IRequestHandler<RemoveParticipantCommand>
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;

    public RemoveParticipantCommandHandler(ITripRepository tripRepository, ITripParticipantRepository participantRepository)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
    }

    public async Task Handle(RemoveParticipantCommand request, CancellationToken cancellationToken)
    {
        _ = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var requester = await _participantRepository.GetAsync(request.TripId, request.RequestingUserId, cancellationToken);
        if (requester is null || !requester.IsAdmin)
        {
            throw new NotTripAdminException();
        }

        var target = await _participantRepository.GetAsync(request.TripId, request.ParticipantUserId, cancellationToken)
            ?? throw new ParticipantNotFoundException();

        if (target.IsAdmin)
        {
            var adminCount = await _participantRepository.CountAdminsAsync(request.TripId, cancellationToken);
            if (adminCount <= 1)
            {
                throw new CannotRemoveLastAdminException();
            }
        }

        _participantRepository.Remove(target);
        await _participantRepository.SaveChangesAsync(cancellationToken);
    }
}
