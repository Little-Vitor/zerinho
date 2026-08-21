using UserService.Domain.Entities;

namespace UserService.Domain.Services;

public interface IUserProfileRepository
{
    Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<UserProfile?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<List<UserProfile>> GetByEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default);
    Task<List<UserProfile>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(UserProfile profile, CancellationToken ct = default);
    void Update(UserProfile profile);
    void Remove(UserProfile profile);
    Task SaveChangesAsync(CancellationToken ct = default);
}
