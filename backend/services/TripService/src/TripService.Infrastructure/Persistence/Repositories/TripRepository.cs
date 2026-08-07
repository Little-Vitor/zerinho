using Microsoft.EntityFrameworkCore;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Infrastructure.Persistence.Repositories;

public class TripRepository : ITripRepository
{
    private readonly TripDbContext _context;

    public TripRepository(TripDbContext context)
    {
        _context = context;
    }

    public Task<Trip?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Trips.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task AddAsync(Trip trip, CancellationToken ct = default) =>
        _context.Trips.AddAsync(trip, ct).AsTask();

    public void Update(Trip trip) => _context.Trips.Update(trip);

    public void Remove(Trip trip) => _context.Trips.Remove(trip);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
