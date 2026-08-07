using ExpenseService.Domain.Services;
using FluentAssertions;
using Xunit;

namespace ExpenseService.UnitTests.Domain;

public class ExpenseSplitCalculatorTests
{
    [Fact]
    public void SplitEqually_ComDivisaoExata_DivideIgualmente()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();

        var result = ExpenseSplitCalculator.SplitEqually(100m, [userA, userB]);

        result[userA].Should().Be(50m);
        result[userB].Should().Be(50m);
    }

    [Fact]
    public void SplitEqually_ComResto_DistribuiCentavosSemPerderPrecisao()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var userC = Guid.NewGuid();

        var result = ExpenseSplitCalculator.SplitEqually(100m, [userA, userB, userC]);

        result.Values.Sum().Should().Be(100m);
        result[userA].Should().Be(33.34m);
        result[userB].Should().Be(33.33m);
        result[userC].Should().Be(33.33m);
    }

    [Fact]
    public void SplitEqually_ComUmUnicoParticipante_RecebeValorTotal()
    {
        var user = Guid.NewGuid();

        var result = ExpenseSplitCalculator.SplitEqually(75.5m, [user]);

        result[user].Should().Be(75.5m);
    }

    [Fact]
    public void SplitEqually_SemParticipantes_LancaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => ExpenseSplitCalculator.SplitEqually(100m, []));
    }

    [Theory]
    [InlineData(10.00, 3)]
    [InlineData(1.00, 7)]
    [InlineData(999.99, 4)]
    [InlineData(0.03, 3)]
    public void SplitEqually_SomaSempreIgualAoTotal(decimal amount, int participantCount)
    {
        var participants = Enumerable.Range(0, participantCount).Select(_ => Guid.NewGuid()).ToList();

        var result = ExpenseSplitCalculator.SplitEqually(amount, participants);

        result.Values.Sum().Should().Be(amount);
    }
}
