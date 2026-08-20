using AuthService.Application.DTOs;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using MediatR;

namespace AuthService.Application.Commands;

public record RegisterCommand(string Email, string Password, string Name) : IRequest<AuthResultDto>;

public class EmailAlreadyInUseException : Exception
{
    public EmailAlreadyInUseException() : base("Este e-mail já está cadastrado.") { }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResultDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IIntegrationEventPublisher _eventPublisher;

    private static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator,
        IIntegrationEventPublisher eventPublisher)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
        _eventPublisher = eventPublisher;
    }

    public async Task<AuthResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await _userRepository.ExistsByEmailAsync(request.Email, cancellationToken))
        {
            throw new EmailAlreadyInUseException();
        }

        var passwordHash = _passwordHasher.Hash(request.Password);
        var user = new User(request.Email, passwordHash, request.Name);

        var approvalTokenPlainText = _tokenGenerator.GenerateRefreshTokenPlainText();
        user.SetApprovalToken(_tokenGenerator.Hash(approvalTokenPlainText));

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishAdminApprovalRequestedAsync(
            new AdminApprovalRequestedEvent(user.Id, user.Name, user.Email, approvalTokenPlainText),
            cancellationToken);

        var accessToken = _tokenGenerator.GenerateAccessToken(user.Id, user.Email, user.Name);
        var refreshTokenPlainText = _tokenGenerator.GenerateRefreshTokenPlainText();
        var refreshToken = new RefreshToken(user.Id, _tokenGenerator.Hash(refreshTokenPlainText), RefreshTokenLifetime);

        await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
        await _refreshTokenRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishUserRegisteredAsync(
            new UserRegisteredEvent(user.Id, user.Email, user.Name),
            cancellationToken);

        return new AuthResultDto(
            accessToken.Token,
            accessToken.ExpiresAt,
            refreshTokenPlainText,
            user.Id,
            user.Email,
            user.Name);
    }
}
