using TripService.Domain.Entities;

namespace TripService.Domain.Services;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(Trip trip, CancellationToken ct = default);
    void Update(Trip trip);
    void Remove(Trip trip);
    Task SaveChangesAsync(CancellationToken ct = default);
}
