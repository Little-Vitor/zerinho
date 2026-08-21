namespace TripService.Domain.Entities;

public class Invitation
{
    public Guid Id { get; private set; }
    public Guid TripId { get; private set; }
    public string? Email { get; private set; }
    public string Token { get; private set; } = default!;
    public InvitationStatus Status { get; private set; }
    public Guid InvitedBy { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public bool IsValid => Status == InvitationStatus.Pending && ExpiresAt > DateTime.UtcNow;

    private Invitation() { }

    public Invitation(Guid tripId, string? email, string token, TimeSpan lifetime, Guid invitedBy)
    {
        Id = Guid.NewGuid();
        TripId = tripId;
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        Token = token;
        Status = InvitationStatus.Pending;
        InvitedBy = invitedBy;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = CreatedAt.Add(lifetime);
    }

    public void Accept()
    {
        Status = InvitationStatus.Accepted;
    }
}
