using TripService.Domain.Entities;

namespace TripService.Domain.Services;

public interface ITripParticipantRepository
{
    Task<TripParticipant?> GetAsync(Guid tripId, Guid userId, CancellationToken ct = default);
    Task<List<TripParticipant>> ListByTripAsync(Guid tripId, CancellationToken ct = default);
    Task<List<TripParticipant>> ListByUserAsync(Guid userId, CancellationToken ct = default);
    Task<int> CountAdminsAsync(Guid tripId, CancellationToken ct = default);
    Task AddAsync(TripParticipant participant, CancellationToken ct = default);
    void Remove(TripParticipant participant);
    Task SaveChangesAsync(CancellationToken ct = default);
}
