namespace UserService.Domain.Entities;

public class UserProfile
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public string? AvatarUrl { get; private set; }
    public string? PixKey { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private UserProfile() { }

    public UserProfile(Guid id, string email, string name)
    {
        Id = id;
        Email = email;
        Name = name;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string name, string? avatarUrl, string? pixKey)
    {
        Name = name.Trim();
        AvatarUrl = avatarUrl;
        PixKey = string.IsNullOrWhiteSpace(pixKey) ? null : pixKey.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAvatarUrl(string avatarUrl)
    {
        AvatarUrl = avatarUrl;
        UpdatedAt = DateTime.UtcNow;
    }
}
