using Microsoft.EntityFrameworkCore;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Infrastructure.Persistence.Repositories;

public class TripParticipantRepository : ITripParticipantRepository
{
    private readonly TripDbContext _context;

    public TripParticipantRepository(TripDbContext context)
    {
        _context = context;
    }

    public Task<TripParticipant?> GetAsync(Guid tripId, Guid userId, CancellationToken ct = default) =>
        _context.TripParticipants.FirstOrDefaultAsync(p => p.TripId == tripId && p.UserId == userId, ct);

    public Task<List<TripParticipant>> ListByTripAsync(Guid tripId, CancellationToken ct = default) =>
        _context.TripParticipants.Where(p => p.TripId == tripId).ToListAsync(ct);

    public Task<List<TripParticipant>> ListByUserAsync(Guid userId, CancellationToken ct = default) =>
        _context.TripParticipants.Where(p => p.UserId == userId).ToListAsync(ct);

    public Task<int> CountAdminsAsync(Guid tripId, CancellationToken ct = default) =>
        _context.TripParticipants.CountAsync(p => p.TripId == tripId && p.Role == TripRole.Admin, ct);

    public Task AddAsync(TripParticipant participant, CancellationToken ct = default) =>
        _context.TripParticipants.AddAsync(participant, ct).AsTask();

    public void Remove(TripParticipant participant) => _context.TripParticipants.Remove(participant);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
