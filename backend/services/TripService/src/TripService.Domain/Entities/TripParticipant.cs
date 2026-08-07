namespace TripService.Domain.Entities;

public class TripParticipant
{
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public Guid UserId { get; private set; }
    public TripRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }

    private TripParticipant() { }

    public TripParticipant(Guid tripId, Guid userId, TripRole role)
    {
        Id = Guid.NewGuid();
        TripId = tripId;
        UserId = userId;
        Role = role;
        JoinedAt = DateTime.UtcNow;
    }

    public bool IsAdmin => Role == TripRole.Admin;

    public void PromoteToAdmin() => Role = TripRole.Admin;
}
