using Microsoft.EntityFrameworkCore;
using TripService.Domain.Entities;
using TripService.Domain.Services;

namespace TripService.Infrastructure.Persistence.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly TripDbContext _context;

    public NotificationRepository(TripDbContext context)
    {
        _context = context;
    }

    public Task<Notification?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);

    public Task<Notification?> GetByUserAndTokenAsync(Guid userId, string invitationToken, CancellationToken ct = default) =>
        _context.Notifications.FirstOrDefaultAsync(n => n.UserId == userId && n.InvitationToken == invitationToken, ct);

    public Task<List<Notification>> ListByUserAsync(Guid userId, CancellationToken ct = default) =>
        _context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(50)
            .ToListAsync(ct);

    public Task AddAsync(Notification notification, CancellationToken ct = default) =>
        _context.Notifications.AddAsync(notification, ct).AsTask();

    public void Update(Notification notification) => _context.Notifications.Update(notification);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
