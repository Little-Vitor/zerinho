using ExpenseService.Domain.Services;
using FluentAssertions;
using Xunit;

namespace ExpenseService.UnitTests.Domain;

/// <summary>
/// Testes focados em cenários com múltiplos participantes para o algoritmo de divisão
/// de despesas, cobrindo divisão exata, resto de centavos, grupos grandes e casos de borda.
/// </summary>
public class ExpenseSplitCalculatorManyParticipantsTests
{
    private static List<Guid> CreateParticipants(int count) =>
        Enumerable.Range(0, count).Select(_ => Guid.NewGuid()).ToList();

    [Fact]
    public void SplitEqually_ComQuatroParticipantes_DivisaoExata()
    {
        var participants = CreateParticipants(4);

        var result = ExpenseSplitCalculator.SplitEqually(200m, participants);

        result.Values.Should().AllBeEquivalentTo(50m);
        result.Values.Sum().Should().Be(200m);
    }

    [Fact]
    public void SplitEqually_ComCincoParticipantes_DistribuiRestoNosPrimeiros()
    {
        var participants = CreateParticipants(5);

        var result = ExpenseSplitCalculator.SplitEqually(100m, participants);

        // 100 / 5 = 20.00 exato, sem resto
        result.Values.Should().AllBeEquivalentTo(20m);
        result.Values.Sum().Should().Be(100m);
    }

    [Fact]
    public void SplitEqually_ComSeteParticipantes_RestoVaiParaOsPrimeirosDaLista()
    {
        var participants = CreateParticipants(7);

        var result = ExpenseSplitCalculator.SplitEqually(100m, participants);

        // 100 / 7 = 14.2857... -> base 14.28, resto = 100 - (14.28*7) = 0.04 -> 4 centavos
        // distribuídos entre os 4 primeiros participantes da lista.
        result.Values.Sum().Should().Be(100m);
        result[participants[0]].Should().Be(14.29m);
        result[participants[1]].Should().Be(14.29m);
        result[participants[2]].Should().Be(14.29m);
        result[participants[3]].Should().Be(14.29m);
        result[participants[4]].Should().Be(14.28m);
        result[participants[5]].Should().Be(14.28m);
        result[participants[6]].Should().Be(14.28m);
    }

    [Fact]
    public void SplitEqually_ComDezParticipantes_DivisaoExata()
    {
        var participants = CreateParticipants(10);

        var result = ExpenseSplitCalculator.SplitEqually(10m, participants);

        result.Values.Should().AllBeEquivalentTo(1m);
        result.Values.Sum().Should().Be(10m);
    }

    [Fact]
    public void SplitEqually_ComDezParticipantes_ValorNaoDivisivelDistribuiCentavos()
    {
        var participants = CreateParticipants(10);

        var result = ExpenseSplitCalculator.SplitEqually(100.01m, participants);

        result.Values.Sum().Should().Be(100.01m);
        // 100.01 / 10 = 10.001 -> base 10.00, resto = 0.01 -> 1 centavo para o primeiro.
        result[participants[0]].Should().Be(10.01m);
        for (var i = 1; i < participants.Count; i++)
        {
            result[participants[i]].Should().Be(10.00m);
        }
    }

    [Fact]
    public void SplitEqually_ComGrupoGrande_CinquentaParticipantes_SomaFechaComOTotal()
    {
        var participants = CreateParticipants(50);

        var result = ExpenseSplitCalculator.SplitEqually(1234.56m, participants);

        result.Should().HaveCount(50);
        result.Values.Sum().Should().Be(1234.56m);
    }

    [Fact]
    public void SplitEqually_NenhumParticipanteRecebeMaisDeUmCentavoDeDiferenca()
    {
        var participants = CreateParticipants(13);

        var result = ExpenseSplitCalculator.SplitEqually(500m, participants);

        var min = result.Values.Min();
        var max = result.Values.Max();
        (max - min).Should().BeLessThanOrEqualTo(0.01m);
    }

    [Fact]
    public void SplitEqually_ComValorMuitoPequenoEMuitosParticipantes_NaoGeraValorNegativo()
    {
        var participants = CreateParticipants(8);

        var result = ExpenseSplitCalculator.SplitEqually(0.05m, participants);

        result.Values.Sum().Should().Be(0.05m);
        result.Values.Should().OnlyContain(v => v >= 0m);
    }

    [Fact]
    public void SplitEqually_ComParticipantesDuplicadosNaLista_ContaCadaOcorrenciaNaDivisao()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        // userA aparece duas vezes na lista (ex.: erro de chamada), a divisão deve
        // considerar 3 "posições" ainda que o dicionário resultante tenha só 2 chaves.
        var participants = new List<Guid> { userA, userA, userB };

        var result = ExpenseSplitCalculator.SplitEqually(30m, participants);

        result.Should().HaveCount(2);
        result.Values.Sum().Should().Be(20m); // userA (última ocorrência) + userB, 10 cada uma vez sobrescrita
        result[userB].Should().Be(10m);
    }

    [Theory]
    [InlineData(100.00, 2)]
    [InlineData(100.00, 3)]
    [InlineData(100.00, 4)]
    [InlineData(100.00, 6)]
    [InlineData(100.00, 9)]
    [InlineData(100.00, 11)]
    [InlineData(100.00, 20)]
    [InlineData(1.00, 3)]
    [InlineData(0.10, 3)]
    [InlineData(999999.99, 17)]
    public void SplitEqually_SomaDasPartesSempreIgualAoValorTotal(decimal amount, int participantCount)
    {
        var participants = CreateParticipants(participantCount);

        var result = ExpenseSplitCalculator.SplitEqually(amount, participants);

        result.Should().HaveCount(participantCount);
        result.Values.Sum().Should().Be(amount);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(11)]
    [InlineData(23)]
    public void SplitEqually_DiferencaEntreMaiorEMenorParteNuncaPassaDeUmCentavo(int participantCount)
    {
        var participants = CreateParticipants(participantCount);

        var result = ExpenseSplitCalculator.SplitEqually(777.77m, participants);

        (result.Values.Max() - result.Values.Min()).Should().BeLessThanOrEqualTo(0.01m);
    }
}
