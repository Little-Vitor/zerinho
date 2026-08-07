namespace TripService.Domain.Entities;

public class Notification
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TripId { get; private set; }
    public string TripName { get; private set; } = default!;
    public string InvitationToken { get; private set; } = default!;
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Notification() { }

    public Notification(Guid userId, Guid tripId, string tripName, string invitationToken)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        TripId = tripId;
        TripName = tripName;
        InvitationToken = invitationToken;
        IsRead = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsRead()
    {
        IsRead = true;
    }
}
