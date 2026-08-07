using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using MediatR;

namespace AuthService.Application.Commands;

public record ForgotPasswordCommand(string Email) : IRequest;

public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _resetTokenRepository;
    private readonly ITokenGenerator _tokenGenerator;
    private readonly IIntegrationEventPublisher _eventPublisher;

    private static readonly TimeSpan ResetTokenLifetime = TimeSpan.FromMinutes(30);

    public ForgotPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository resetTokenRepository,
        ITokenGenerator tokenGenerator,
        IIntegrationEventPublisher eventPublisher)
    {
        _userRepository = userRepository;
        _resetTokenRepository = resetTokenRepository;
        _tokenGenerator = tokenGenerator;
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        // Não revela se o e-mail existe ou não, para evitar enumeração de contas.
        if (user is null)
        {
            return;
        }

        var plainTextToken = _tokenGenerator.GenerateRefreshTokenPlainText();
        var resetToken = new PasswordResetToken(user.Id, _tokenGenerator.Hash(plainTextToken), ResetTokenLifetime);

        await _resetTokenRepository.AddAsync(resetToken, cancellationToken);
        await _resetTokenRepository.SaveChangesAsync(cancellationToken);

        await _eventPublisher.PublishPasswordResetRequestedAsync(
            new PasswordResetRequestedEvent(user.Id, user.Email, user.Name, plainTextToken),
            cancellationToken);
    }
}
