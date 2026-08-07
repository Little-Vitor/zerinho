using AuthService.Domain.Entities;

namespace AuthService.Domain.Services;

public interface IPasswordResetTokenRepository
{
    Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(PasswordResetToken token, CancellationToken ct = default);
    void Update(PasswordResetToken token);
    Task SaveChangesAsync(CancellationToken ct = default);
}
