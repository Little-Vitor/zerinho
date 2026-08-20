using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using MediatR;

namespace AuthService.Application.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("E-mail ou senha inválidos.") { }
}

public class AccountPendingApprovalException : Exception
{
    public AccountPendingApprovalException()
        : base("Seu cadastro ainda está aguardando liberação. Você será avisado por e-mail quando puder acessar.") { }
}

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;

    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    public LoginCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken)
            ?? throw new InvalidCredentialsException();

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        if (!user.IsApproved)
        {
            throw new AccountPendingApprovalException();
        }

        var accessToken = _tokenGenerator.GenerateAccessToken(user.Id, user.Email, user.Name);
        var refreshTokenPlainText = _tokenGenerator.GenerateRefreshTokenPlainText();
        var refreshToken = new RefreshToken(user.Id, _tokenGenerator.Hash(refreshTokenPlainText), RefreshTokenLifetime);

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _refreshTokenRepository.SaveChangesAsync(cancellationToken);

        return new AuthResultDto(
            accessToken.Token,
            accessToken.ExpiresAt,
            refreshTokenPlainText,
            user.Id,
            user.Email,
            user.Name);
    }
}
