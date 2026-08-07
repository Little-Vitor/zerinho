using AuthService.Application.Commands;
using AuthService.Application.Interfaces;
using AuthService.Domain.Entities;
using AuthService.Domain.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace AuthService.UnitTests.Commands;

public class RefreshTokenCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepository = new();
    private readonly Mock<ITokenGenerator> _tokenGenerator = new();

    private RefreshTokenCommandHandler CreateHandler() => new(
        _userRepository.Object,
        _refreshTokenRepository.Object,
        _tokenGenerator.Object);

    [Fact]
    public async Task Handle_ComTokenAtivo_RevogaAntigoERetornaNovoPar()
    {
        var user = new User("user@example.com", "hash", "Usuário Teste");
        var existingToken = new RefreshToken(user.Id, "hash-antigo", TimeSpan.FromDays(7));

        _tokenGenerator.Setup(t => t.Hash("plain-antigo")).Returns("hash-antigo");
        _refreshTokenRepository.Setup(r => r.GetByTokenHashAsync("hash-antigo", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingToken);
        _userRepository.Setup(r => r.GetByIdAsync(user.Id, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _tokenGenerator.Setup(t => t.GenerateRefreshTokenPlainText()).Returns("plain-novo");
        _tokenGenerator.Setup(t => t.Hash("plain-novo")).Returns("hash-novo");
        _tokenGenerator.Setup(t => t.GenerateAccessToken(user.Id, user.Email, user.Name))
            .Returns(new AccessTokenResult("access-novo", DateTime.UtcNow.AddMinutes(15)));

        var handler = CreateHandler();
        var result = await handler.Handle(new RefreshTokenCommand("plain-antigo"), CancellationToken.None);

        result.RefreshToken.Should().Be("plain-novo");
        existingToken.IsActive.Should().BeFalse();
        _refreshTokenRepository.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ComTokenJaRevogado_LancaInvalidRefreshTokenException()
    {
        var user = new User("user@example.com", "hash", "Usuário Teste");
        var revokedToken = new RefreshToken(user.Id, "hash-revogado", TimeSpan.FromDays(7));
        revokedToken.Revoke();

        _tokenGenerator.Setup(t => t.Hash("plain-revogado")).Returns("hash-revogado");
        _refreshTokenRepository.Setup(r => r.GetByTokenHashAsync("hash-revogado", It.IsAny<CancellationToken>()))
            .ReturnsAsync(revokedToken);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("plain-revogado"), CancellationToken.None));
    }

    [Fact]
    public async Task Handle_ComTokenInexistente_LancaInvalidRefreshTokenException()
    {
        _tokenGenerator.Setup(t => t.Hash(It.IsAny<string>())).Returns("qualquer-hash");
        _refreshTokenRepository.Setup(r => r.GetByTokenHashAsync("qualquer-hash", It.IsAny<CancellationToken>()))
            .ReturnsAsync((RefreshToken?)null);

        var handler = CreateHandler();

        await Assert.ThrowsAsync<InvalidRefreshTokenException>(() =>
            handler.Handle(new RefreshTokenCommand("inexistente"), CancellationToken.None));
    }
}
