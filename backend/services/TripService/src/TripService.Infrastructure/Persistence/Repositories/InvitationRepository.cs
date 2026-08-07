using Microsoft.EntityFrameworkCore;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Infrastructure.Persistence.Repositories;

public class InvitationRepository : IInvitationRepository
{
    private readonly TripDbContext _context;

    public InvitationRepository(TripDbContext context)
    {
        _context = context;
    }

    public Task<Invitation?> GetByTokenAsync(string token, CancellationToken ct = default) =>
        _context.Invitations.FirstOrDefaultAsync(i => i.Token == token, ct);

    public Task<List<Invitation>> ListByTripAsync(Guid tripId, CancellationToken ct = default) =>
        _context.Invitations.Where(i => i.TripId == tripId).ToListAsync(ct);

    public Task<List<Invitation>> ListRecentByInviterAsync(Guid invitedBy, int take, CancellationToken ct = default) =>
        _context.Invitations
            .Where(i => i.InvitedBy == invitedBy)
            .OrderByDescending(i => i.CreatedAt)
            .Take(take)
            .ToListAsync(ct);

    public Task AddAsync(Invitation invitation, CancellationToken ct = default) =>
        _context.Invitations.AddAsync(invitation, ct).AsTask();

    public void Update(Invitation invitation) => _context.Invitations.Update(invitation);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
