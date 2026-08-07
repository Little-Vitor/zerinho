using TripService.Domain.Entities;

namespace TripService.Domain.Services;

public interface IInvitationRepository
{
    Task<Invitation?> GetByTokenAsync(string token, CancellationToken ct = default);
    Task<List<Invitation>> ListByTripAsync(Guid tripId, CancellationToken ct = default);
    Task<List<Invitation>> ListRecentByInviterAsync(Guid invitedBy, int take, CancellationToken ct = default);
    Task AddAsync(Invitation invitation, CancellationToken ct = default);
    void Update(Invitation invitation);
    Task SaveChangesAsync(CancellationToken ct = default);
}
