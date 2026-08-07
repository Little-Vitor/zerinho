using AuthService.Application.Commands;
using AuthService.Application.Validators;
using FluentAssertions;
using Xunit;

namespace AuthService.UnitTests.Validators;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Theory]
    [InlineData("senha123")]  // sem maiúscula
    [InlineData("SENHA123")]  // sem minúscula
    [InlineData("SenhaSemNumero")]  // sem número
    [InlineData("Sh1")]  // curta demais
    public void Validate_ComSenhaFraca_RetornaErro(string senhaFraca)
    {
        var result = _validator.Validate(new RegisterCommand("user@example.com", senhaFraca, "Nome"));

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_ComSenhaForte_NaoRetornaErro()
    {
        var result = _validator.Validate(new RegisterCommand("user@example.com", "Senha123", "Nome"));

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_ComEmailInvalido_RetornaErro()
    {
        var result = _validator.Validate(new RegisterCommand("nao-e-email", "Senha123", "Nome"));

        result.IsValid.Should().BeFalse();
    }
}
