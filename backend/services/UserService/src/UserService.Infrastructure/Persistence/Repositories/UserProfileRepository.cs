using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Services;

namespace UserService.Infrastructure.Persistence.Repositories;

public class UserProfileRepository : IUserProfileRepository
{
    private readonly UserDbContext _context;

    public UserProfileRepository(UserDbContext context)
    {
        _context = context;
    }

    public Task<UserProfile?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.UserProfiles.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<UserProfile>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct = default) =>
        _context.UserProfiles.Where(p => ids.Contains(p.Id)).ToListAsync(ct);

    public Task<UserProfile?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        // OrderByDescending(CreatedAt) é uma defesa contra e-mails duplicados que podem sobrar
        // de uma exclusão manual direto no auth.users sem limpar users.user_profiles (banco
        // separado) — nesse caso o perfil mais recente é o que corresponde à conta atual.
        _context.UserProfiles
            .Where(p => p.Email.ToLower() == email.Trim().ToLowerInvariant())
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public Task<List<UserProfile>> GetByEmailsAsync(IReadOnlyCollection<string> emails, CancellationToken ct = default)
    {
        var normalized = emails.Select(e => e.Trim().ToLowerInvariant()).ToHashSet();
        return _context.UserProfiles
            .Where(p => normalized.Contains(p.Email.ToLower()))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);
    }

    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default) =>
        _context.UserProfiles.AnyAsync(p => p.Id == id, ct);

    public Task AddAsync(UserProfile profile, CancellationToken ct = default) =>
        _context.UserProfiles.AddAsync(profile, ct).AsTask();

    public void Update(UserProfile profile) => _context.UserProfiles.Update(profile);

    public void Remove(UserProfile profile) => _context.UserProfiles.Remove(profile);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
