using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _context;

    public UserRepository(AuthDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _context.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        _context.Users.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLowerInvariant(), ct);

    public Task<User?> GetByApprovalTokenHashAsync(string approvalTokenHash, CancellationToken ct = default) =>
        _context.Users.FirstOrDefaultAsync(u => u.ApprovalTokenHash == approvalTokenHash, ct);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.Email == email.Trim().ToLowerInvariant(), ct);

    public Task AddAsync(User user, CancellationToken ct = default) =>
        _context.Users.AddAsync(user, ct).AsTask();

    public void Update(User user) => _context.Users.Update(user);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
