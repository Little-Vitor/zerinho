using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using MediatR;

namespace AuthService.Application.Commands;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResultDto>;

public class InvalidRefreshTokenException : Exception
{
    public InvalidRefreshTokenException() : base("Refresh token inválido ou expirado.") { }
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenGenerator _tokenGenerator;

    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenGenerator tokenGenerator)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenGenerator.Hash(request.RefreshToken);
        var existingToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new InvalidRefreshTokenException();

        if (!existingToken.IsActive)
        {
            throw new InvalidRefreshTokenException();
        }

        var user = await _userRepository.GetByIdAsync(existingToken.UserId, cancellationToken)
            ?? throw new InvalidRefreshTokenException();

        var newRefreshTokenPlainText = _tokenGenerator.GenerateRefreshTokenPlainText();
        var newRefreshToken = new RefreshToken(user.Id, _tokenGenerator.Hash(newRefreshTokenPlainText), RefreshTokenLifetime);

        existingToken.Revoke(newRefreshToken.Id);
        _refreshTokenRepository.Update(existingToken);
        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _refreshTokenRepository.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenGenerator.GenerateAccessToken(user.Id, user.Email, user.Name);

        return new AuthResultDto(
            accessToken.Token,
            accessToken.ExpiresAt,
            newRefreshTokenPlainText,
            user.Id,
            user.Email,
            user.Name);
    }
}
