using AuthService.Application.Commands;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<ITokenGenerator> _tokenGenerator = new();

    private LoginCommandHandler CreateHandler() => new(
        _userRepository.Object,
        _refreshTokenRepository.Object,
        _passwordHasher.Object,
        _tokenGenerator.Object);

    [Fact]
    public async Task Handle_ComCredenciaisValidas_RetornaTokens()
    {
        var user = new User("user@example.com", "hash-armazenado", "Usuário Teste");
        _userRepository.Setup(r => r.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify("Senha123", "hash-armazenado")).Returns(true);
        _tokenGenerator.Setup(t => t.GenerateAccessToken(user.Id, user.Email, user.Name))
            .Returns(new AccessTokenResult("access-token", DateTime.UtcNow.AddMinutes(15)));
        _tokenGenerator.Setup(t => t.GenerateRefreshTokenPlainText()).Returns("refresh-plain");
        _tokenGenerator.Setup(t => t.Hash("refresh-plain")).Returns("refresh-hash");

        var handler = CreateHandler();
        var result = await handler.Handle(new LoginCommand("user@example.com", "Senha123"), CancellationToken.None);

        result.AccessToken.Should().Be("access-token");
        result.UserId.Should().Be(user.Id);
    }

    [Fact]
    public async Task Handle_ComSenhaIncorreta_LancaInvalidCredentialsException()
    {
        var user = new User("user@example.com", "hash-armazenado", "Usuário Teste");
        _userRepository.Setup(r => r.GetByEmailAsync("user@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify("errada", "hash-armazenado")).Returns(false);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            handler.Handle(new LoginCommand("user@example.com", "errada"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComUsuarioInexistente_LancaInvalidCredentialsException()
    {
        _userRepository.Setup(r => r.GetByEmailAsync("naoexiste@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidCredentialsException>(() =>
            handler.Handle(new LoginCommand("naoexiste@example.com", "Senha123"), CancellationToken.None));
    }
}
