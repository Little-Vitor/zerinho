import { useQueries } from "@tanstack/react-query";
import { getTripSettlements, listExpensesByTrip } from "../../expenses/api/expensesApi";

/**
 * Para cada evento, indica se ele já está "quitado": tem pelo menos uma
 * despesa lançada e nenhuma transferência pendente no acerto de contas.
 */
export function useTripsSettledStatus(tripIds: string[]) {
  const results = useQueries({
    queries: tripIds.map((tripId) => ({
      queryKey: ["tripSettledStatus", tripId],
      queryFn: async () => {
        const [expenses, settlements] = await Promise.all([
          listExpensesByTrip(tripId),
          getTripSettlements(tripId),
        ]);
        return expenses.length > 0 && settlements.length === 0;
      },
      enabled: !!tripId,
    })),
  });

  const statusByTripId = new Map(tripIds.map((id, i) => [id, results[i]?.data]));

  return { isSettled: (tripId: string) => statusByTripId.get(tripId) === true };
}
