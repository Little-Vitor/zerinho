using AuthService.Application.Commands;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class RegisterCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<ITokenGenerator> _tokenGenerator = new();
    private readonly Mock<IIntegrationEventPublisher> _eventPublisher = new();

    private RegisterCommandHandler CreateHandler() => new(
        _userRepository.Object,
        _refreshTokenRepository.Object,
        _passwordHasher.Object,
        _tokenGenerator.Object,
        _eventPublisher.Object);

    [Fact]
    public async Task Handle_ComEmailNovo_CriaUsuarioERetornaTokens()
    {
        _userRepository.Setup(r => r.ExistsByEmailAsync("novo@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _passwordHasher.Setup(h => h.Hash("Senha123")).Returns("hash-fake");
        _tokenGenerator.Setup(t => t.GenerateAccessToken(It.IsAny<Guid>(), "novo@example.com", "Novo Usuário"))
            .Returns(new AccessTokenResult("access-token", DateTime.UtcNow.AddMinutes(15)));
        _tokenGenerator.Setup(t => t.GenerateRefreshTokenPlainText()).Returns("refresh-plain");
        _tokenGenerator.Setup(t => t.Hash("refresh-plain")).Returns("refresh-hash");

        var handler = CreateHandler();
        var result = await handler.Handle(new RegisterCommand("novo@example.com", "Senha123", "Novo Usuário"), CancellationToken.None);

        result.AccessToken.Should().Be("access-token");
        result.RefreshToken.Should().Be("refresh-plain");
        result.Email.Should().Be("novo@example.com");
        _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _refreshTokenRepository.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComEmailJaExistente_LancaEmailAlreadyInUseException()
    {
        _userRepository.Setup(r => r.ExistsByEmailAsync("existente@example.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<EmailAlreadyInUseException>(() =>
            handler.Handle(new RegisterCommand("existente@example.com", "Senha123", "Nome"), CancellationToken.None));

        _userRepository.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
