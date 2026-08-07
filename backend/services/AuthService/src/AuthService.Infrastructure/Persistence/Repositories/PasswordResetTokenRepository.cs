using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Persistence.Repositories;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly AuthDbContext _context;

    public PasswordResetTokenRepository(AuthDbContext context)
    {
        _context = context;
    }

    public Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default) =>
        _context.PasswordResetTokens.FirstOrDefaultAsync(p => p.TokenHash == tokenHash, ct);

    public Task AddAsync(PasswordResetToken token, CancellationToken ct = default) =>
        _context.PasswordResetTokens.AddAsync(token, ct).AsTask();

    public void Update(PasswordResetToken token) => _context.PasswordResetTokens.Update(token);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
