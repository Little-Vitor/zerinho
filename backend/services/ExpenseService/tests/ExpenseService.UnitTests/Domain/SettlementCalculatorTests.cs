using ExpenseService.Domain.Services;
using FluentAssertions;
using Xunit;

namespace ExpenseService.UnitTests.Domain;

public class SettlementCalculatorTests
{
    [Fact]
    public void Calculate_ExemploDoEnunciado_JoaoRecebeDePedro()
    {
        // João pagou R$100, Pedro pagou R$50, dividido igualmente entre os dois (R$75 cada).
        var joao = Guid.NewGuid();
        var pedro = Guid.NewGuid();

        var balances = new Dictionary<Guid, decimal>
        {
            [joao] = 25m,   // pagou 100, deveria pagar 75 -> +25 a receber
            [pedro] = -25m, // pagou 50, deveria pagar 75 -> -25 a pagar
        };

        var transfers = SettlementCalculator.Calculate(balances);

        transfers.Should().ContainSingle();
        transfers[0].FromUserId.Should().Be(pedro);
        transfers[0].ToUserId.Should().Be(joao);
        transfers[0].Amount.Should().Be(25m);
    }

    [Fact]
    public void Calculate_ComTresPessoas_MinimizaNumeroDeTransferencias()
    {
        // Documentação do pedido: João recebe 70, Pedro deve 40, Maria deve 30.
        var joao = Guid.NewGuid();
        var pedro = Guid.NewGuid();
        var maria = Guid.NewGuid();

        var balances = new Dictionary<Guid, decimal>
        {
            [joao] = 70m,
            [pedro] = -40m,
            [maria] = -30m,
        };

        var transfers = SettlementCalculator.Calculate(balances);

        transfers.Should().HaveCount(2);
        transfers.Should().Contain(t => t.FromUserId == pedro && t.ToUserId == joao && t.Amount == 40m);
        transfers.Should().Contain(t => t.FromUserId == maria && t.ToUserId == joao && t.Amount == 30m);
    }

    [Fact]
    public void Calculate_ComSaldosZerados_NaoGeraTransferencias()
    {
        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();

        var balances = new Dictionary<Guid, decimal> { [userA] = 0m, [userB] = 0m };

        SettlementCalculator.Calculate(balances).Should().BeEmpty();
    }

    [Fact]
    public void Calculate_ComUmaUnicaPessoa_NaoGeraTransferencias()
    {
        var balances = new Dictionary<Guid, decimal> { [Guid.NewGuid()] = 0m };

        SettlementCalculator.Calculate(balances).Should().BeEmpty();
    }

    [Fact]
    public void Calculate_NuncaGeraMaisTransferenciasQueParticipantesMenosUm()
    {
        var participants = Enumerable.Range(0, 6).Select(_ => Guid.NewGuid()).ToList();
        var balances = new Dictionary<Guid, decimal>
        {
            [participants[0]] = 50m,
            [participants[1]] = 30m,
            [participants[2]] = -10m,
            [participants[3]] = -20m,
            [participants[4]] = -25m,
            [participants[5]] = -25m,
        };

        var transfers = SettlementCalculator.Calculate(balances);

        transfers.Count.Should().BeLessThanOrEqualTo(participants.Count - 1);

        var netByUser = participants.ToDictionary(p => p, _ => 0m);
        foreach (var transfer in transfers)
        {
            netByUser[transfer.FromUserId] -= transfer.Amount;
            netByUser[transfer.ToUserId] += transfer.Amount;
        }

        foreach (var participant in participants)
        {
            netByUser[participant].Should().Be(balances[participant]);
        }
    }
}
