namespace ExpenseService.Domain.Services;

public record SettlementTransfer(Guid FromUserId, Guid ToUserId, decimal Amount);

public static class SettlementCalculator
{
    /// <summary>
    /// Recebe o saldo de cada participante (positivo = tem a receber, negativo = deve)
    /// e retorna o conjunto mínimo de transferências necessárias para zerar todos os saldos.
    /// </summary>
    public static IReadOnlyList<SettlementTransfer> Calculate(IReadOnlyDictionary<Guid, decimal> balances)
    {
        const decimal tolerance = 0.005m;

        var creditors = balances.Where(b => b.Value > tolerance).ToDictionary(b => b.Key, b => b.Value);
        var debtors = balances.Where(b => b.Value < -tolerance).ToDictionary(b => b.Key, b => -b.Value);

        var transfers = new List<SettlementTransfer>();

        while (creditors.Count > 0 && debtors.Count > 0)
        {
            var topCreditor = creditors.OrderByDescending(c => c.Value).First();
            var topDebtor = debtors.OrderByDescending(d => d.Value).First();

            var amount = Math.Min(topCreditor.Value, topDebtor.Value);
            var roundedAmount = Math.Round(amount, 2);

            if (roundedAmount > 0)
            {
                transfers.Add(new SettlementTransfer(topDebtor.Key, topCreditor.Key, roundedAmount));
            }

            var remainingCredit = topCreditor.Value - amount;
            var remainingDebt = topDebtor.Value - amount;

            if (remainingCredit <= tolerance)
            {
                creditors.Remove(topCreditor.Key);
            }
            else
            {
                creditors[topCreditor.Key] = remainingCredit;
            }

            if (remainingDebt <= tolerance)
            {
                debtors.Remove(topDebtor.Key);
            }
            else
            {
                debtors[topDebtor.Key] = remainingDebt;
            }
        }

        return transfers;
    }
}
