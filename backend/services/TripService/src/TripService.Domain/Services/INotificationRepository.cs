using TripService.Domain.Entities;

namespace TripService.Domain.Services;

public interface INotificationRepository
{
    Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Notification?> GetByUserAndTokenAsync(Guid userId, string invitationToken, CancellationToken ct = default);
    Task<List<Notification>> ListByUserAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Notification notification, CancellationToken ct = default);
    void Update(Notification notification);
    Task SaveChangesAsync(CancellationToken ct = default);
}
