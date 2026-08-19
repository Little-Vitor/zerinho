import { useQueries } from "@tanstack/react-query";
import { getTripSettlements, listExpensesByTrip } from "../../expenses/api/expensesApi";

interface TripSettledInfo {
  settled: boolean;
  awaitingConfirmation: boolean;
}

/**
 * Para cada evento, indica:
 * - se já está "quitado": tem pelo menos uma despesa lançada, nenhuma
 *   transferência pendente e nenhum pagamento aguardando confirmação;
 * - se há algum pagamento marcado como pago mas ainda não confirmado por
 *   quem recebeu.
 */
export function useTripsSettledStatus(tripIds: string[]) {
  const results = useQueries({
    queries: tripIds.map((tripId) => ({
      queryKey: ["tripSettledStatus", tripId],
      queryFn: async (): Promise<TripSettledInfo> => {
        const [expenses, settlementsResult] = await Promise.all([
          listExpensesByTrip(tripId),
          getTripSettlements(tripId),
        ]);
        const awaitingConfirmation = settlementsResult.pendingConfirmations.length > 0;
        const settled =
          expenses.length > 0 && settlementsResult.transfers.length === 0 && !awaitingConfirmation;
        return { settled, awaitingConfirmation };
      },
      enabled: !!tripId,
      staleTime: 60_000,
    })),
  });

  const infoByTripId = new Map(tripIds.map((id, i) => [id, results[i]?.data]));

  return {
    isSettled: (tripId: string) => infoByTripId.get(tripId)?.settled === true,
    isAwaitingConfirmation: (tripId: string) => infoByTripId.get(tripId)?.awaitingConfirmation === true,
  };
}
