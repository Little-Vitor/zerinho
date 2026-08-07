using AuthService.Domain.Entities;

namespace AuthService.Domain.Services;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);
    Task AddAsync(RefreshToken token, CancellationToken ct = default);
    void Update(RefreshToken token);
    Task SaveChangesAsync(CancellationToken ct = default);
}
