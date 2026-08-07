namespace ExpenseService.Domain.Services;

public static class ExpenseSplitCalculator
{
    /// <summary>
    /// Divide o valor total igualmente entre os participantes, distribuindo os centavos
    /// residuais (de arredondamento) entre os primeiros participantes da lista, garantindo
    /// que a soma das partes seja exatamente igual ao valor total.
    /// </summary>
    public static IReadOnlyDictionary<Guid, decimal> SplitEqually(decimal totalAmount, IReadOnlyList<Guid> participantUserIds)
    {
        if (participantUserIds.Count == 0)
        {
            throw new ArgumentException("A despesa precisa de ao menos um participante.", nameof(participantUserIds));
        }

        var baseShare = Math.Floor(totalAmount / participantUserIds.Count * 100) / 100;
        var totalDistributed = baseShare * participantUserIds.Count;
        var remainderCents = (int)Math.Round((totalAmount - totalDistributed) * 100);

        var result = new Dictionary<Guid, decimal>();
        for (var i = 0; i < participantUserIds.Count; i++)
        {
            var share = baseShare;
            if (i < remainderCents)
            {
                share += 0.01m;
            }
            result[participantUserIds[i]] = share;
        }

        return result;
    }
}
