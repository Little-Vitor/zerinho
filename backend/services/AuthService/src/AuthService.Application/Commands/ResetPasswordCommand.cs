using AuthService.Application.Interfaces;
using AuthService.Domain.Services;
using MediatR;

namespace AuthService.Application.Commands;

public record ResetPasswordCommand(string Token, string NewPassword) : IRequest;

public class InvalidResetTokenException : Exception
{
    public InvalidResetTokenException() : base("Token de recuperação inválido ou expirado.") { }
}

public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _resetTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenGenerator _tokenGenerator;

    public ResetPasswordCommandHandler(
        IUserRepository userRepository,
        IPasswordResetTokenRepository resetTokenRepository,
        IPasswordHasher passwordHasher,
        ITokenGenerator tokenGenerator)
    {
        _userRepository = userRepository;
        _resetTokenRepository = resetTokenRepository;
        _passwordHasher = passwordHasher;
        _tokenGenerator = tokenGenerator;
    }

    public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenGenerator.Hash(request.Token);
        var resetToken = await _resetTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken)
            ?? throw new InvalidResetTokenException();

        if (!resetToken.IsValid)
        {
            throw new InvalidResetTokenException();
        }

        var user = await _userRepository.GetByIdAsync(resetToken.UserId, cancellationToken)
            ?? throw new InvalidResetTokenException();

        user.ChangePassword(_passwordHasher.Hash(request.NewPassword));
        _userRepository.Update(user);
        await _userRepository.SaveChangesAsync(cancellationToken);

        resetToken.MarkUsed();
        _resetTokenRepository.Update(resetToken);
        await _resetTokenRepository.SaveChangesAsync(cancellationToken);
    }
}
