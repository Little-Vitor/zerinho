using MediatR;
using TripService.Application.DTOs;
using TripService.Application.Exceptions;
using TripService.Application.Interfaces;
using TripService.Domain.Services;

namespace TripService.Application.Commands;

public record UploadTripImageCommand(
    Guid RequestingUserId,
    Guid TripId,
    Stream Content,
    string FileName,
    string ContentType,
    long ContentLength) : IRequest<TripDto>;

public class InvalidTripImageException : Exception
{
    public InvalidTripImageException(string message) : base(message) { }
}

public class UploadTripImageCommandHandler : IRequestHandler<UploadTripImageCommand, TripDto>
{
    private static readonly HashSet<string> AllowedContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg", "image/png", "image/webp",
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private readonly ITripRepository _tripRepository;
    private readonly ITripParticipantRepository _participantRepository;
    private readonly IFileStorage _fileStorage;

    public UploadTripImageCommandHandler(
        ITripRepository tripRepository,
        ITripParticipantRepository participantRepository,
        IFileStorage fileStorage)
    {
        _tripRepository = tripRepository;
        _participantRepository = participantRepository;
        _fileStorage = fileStorage;
    }

    public async Task<TripDto> Handle(UploadTripImageCommand request, CancellationToken cancellationToken)
    {
        if (request.ContentLength <= 0 || request.ContentLength > MaxFileSizeBytes)
        {
            throw new InvalidTripImageException("A imagem deve ter até 5MB.");
        }

        if (!AllowedContentTypes.Contains(request.ContentType))
        {
            throw new InvalidTripImageException("Formato de imagem não suportado. Envie JPG, PNG ou WEBP.");
        }

        var trip = await _tripRepository.GetByIdAsync(request.TripId, cancellationToken)
            ?? throw new TripNotFoundException();

        var requester = await _participantRepository.GetAsync(request.TripId, request.RequestingUserId, cancellationToken);
        if (requester is null || !requester.IsAdmin)
        {
            throw new NotTripAdminException();
        }

        var stored = await _fileStorage.SaveAsync(request.Content, request.FileName, request.ContentType, cancellationToken);

        trip.UpdateDetails(trip.Name, trip.Description, trip.StartDate, trip.EndDate, stored.Url, trip.Currency);
        _tripRepository.Update(trip);
        await _tripRepository.SaveChangesAsync(cancellationToken);

        var participants = await _participantRepository.ListByTripAsync(trip.Id, cancellationToken);

        return new TripDto(
            trip.Id, trip.Name, trip.Description, trip.StartDate, trip.EndDate,
            trip.CoverImageUrl, trip.Currency, trip.CreatedBy, trip.Archived,
            participants.Select(p => new ParticipantDto(p.UserId, p.Role.ToString(), p.JoinedAt)).ToList());
    }
}
