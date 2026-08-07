namespace AuthService.Domain.Entities;

public class PasswordResetToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = default!;
    public DateTime ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool Used { get; private set; }

    public bool IsValid => !Used && ExpiresAt > DateTime.UtcNow;

    private PasswordResetToken() { }

    public PasswordResetToken(Guid userId, string tokenHash, TimeSpan lifetime)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        TokenHash = tokenHash;
        CreatedAt = DateTime.UtcNow;
        ExpiresAt = CreatedAt.Add(lifetime);
    }

    public void MarkUsed() => Used = true;
}
