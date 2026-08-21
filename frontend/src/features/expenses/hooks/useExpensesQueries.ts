import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import * as expensesApi from "../api/expensesApi";
import type { Settlement } from "../../../types/settlement";
import type { Expense } from "../../../types/expense";
import { isOfflineError } from "../../../shared/utils/offlineError";

export const expensesKeys = {
  listByTrip: (tripId: string) => ["expenses", "trip", tripId] as const,
  detail: (id: string) => ["expenses", id] as const,
  categories: (tripId: string) => ["categories", tripId] as const,
  attachments: (expenseId: string) => ["attachments", expenseId] as const,
  settlements: (tripId: string) => ["settlements", tripId] as const,
  dashboard: (tripId: string) => ["dashboard", tripId] as const,
  auditLogs: (tripId: string) => ["auditLogs", tripId] as const,
};

export function useExpensesByTrip(tripId: string) {
  return useQuery({ queryKey: expensesKeys.listByTrip(tripId), queryFn: () => expensesApi.listExpensesByTrip(tripId) });
}

export function useCategories(tripId: string) {
  return useQuery({ queryKey: expensesKeys.categories(tripId), queryFn: () => expensesApi.listCategories(tripId) });
}

function buildOptimisticShares(payload: expensesApi.ExpensePayload) {
  const count = payload.participantUserIds.length || 1;
  const share = Math.round((payload.amount / count) * 100) / 100;
  return payload.participantUserIds.map((userId) => ({ userId, shareAmount: share }));
}

/**
 * Cria uma despesa. Se o dispositivo estiver offline, a requisição real fica retida na
 * fila de sincronização do service worker (Background Sync) e é reenviada automaticamente
 * quando a conexão retornar. Enquanto isso, um registro otimista (`pendingSync: true`) é
 * mostrado na tela para que o usuário veja a despesa imediatamente.
 */
export function useCreateExpense(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: expensesApi.ExpensePayload): Promise<Expense> => {
      try {
        return await expensesApi.createExpense(tripId, payload);
      } catch (error) {
        if (isOfflineError(error)) {
          return {
            id: `offline-${crypto.randomUUID()}`,
            tripId,
            name: payload.name,
            description: payload.description ?? null,
            amount: payload.amount,
            expenseDate: payload.expenseDate,
            location: payload.location ?? null,
            categoryId: payload.categoryId,
            paidBy: payload.paidBy,
            createdBy: payload.paidBy,
            settled: false,
            restrictEditToCreator: payload.restrictEditToCreator,
            participants: buildOptimisticShares(payload),
            pendingSync: true,
          };
        }
        throw error;
      }
    },
    onSuccess: (expense) => {
      queryClient.setQueryData<Expense[]>(expensesKeys.listByTrip(tripId), (old) =>
        old ? [expense, ...old] : [expense],
      );
      if (!expense.pendingSync) {
        queryClient.invalidateQueries({ queryKey: expensesKeys.dashboard(tripId) });
        queryClient.invalidateQueries({ queryKey: expensesKeys.settlements(tripId) });
        queryClient.invalidateQueries({ queryKey: ["tripSettledStatus", tripId] });
      }
    },
  });
}

export function useUpdateExpense(tripId: string, expenseId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (payload: expensesApi.ExpensePayload): Promise<Expense> => {
      try {
        return await expensesApi.updateExpense(expenseId, payload);
      } catch (error) {
        if (isOfflineError(error)) {
          return {
            id: expenseId,
            tripId,
            name: payload.name,
            description: payload.description ?? null,
            amount: payload.amount,
            expenseDate: payload.expenseDate,
            location: payload.location ?? null,
            categoryId: payload.categoryId,
            paidBy: payload.paidBy,
            createdBy: payload.paidBy,
            settled: false,
            restrictEditToCreator: payload.restrictEditToCreator,
            participants: buildOptimisticShares(payload),
            pendingSync: true,
          };
        }
        throw error;
      }
    },
    onSuccess: (expense) => {
      queryClient.setQueryData<Expense[]>(expensesKeys.listByTrip(tripId), (old) =>
        old?.map((e) => (e.id === expenseId ? expense : e)),
      );
      queryClient.setQueryData(expensesKeys.detail(expenseId), expense);
      if (!expense.pendingSync) {
        queryClient.invalidateQueries({ queryKey: expensesKeys.dashboard(tripId) });
        queryClient.invalidateQueries({ queryKey: expensesKeys.settlements(tripId) });
        queryClient.invalidateQueries({ queryKey: ["tripSettledStatus", tripId] });
      }
    },
  });
}

export function useDeleteExpense(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: async (expenseId: string) => {
      try {
        await expensesApi.deleteExpense(expenseId);
      } catch (error) {
        if (!isOfflineError(error)) {
          throw error;
        }
        // Offline: a exclusão real fica na fila de sincronização; removemos localmente já.
      }
      return expenseId;
    },
    onSuccess: (expenseId) => {
      queryClient.setQueryData<Expense[]>(expensesKeys.listByTrip(tripId), (old) =>
        old?.filter((e) => e.id !== expenseId),
      );
      queryClient.invalidateQueries({ queryKey: expensesKeys.dashboard(tripId) });
      queryClient.invalidateQueries({ queryKey: expensesKeys.settlements(tripId) });
      queryClient.invalidateQueries({ queryKey: ["tripSettledStatus", tripId] });
    },
  });
}

export function useAttachments(expenseId: string) {
  return useQuery({ queryKey: expensesKeys.attachments(expenseId), queryFn: () => expensesApi.listAttachments(expenseId) });
}

export function useUploadAttachment(expenseId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (file: File) => expensesApi.uploadAttachment(expenseId, file),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: expensesKeys.attachments(expenseId) });
    },
  });
}

export function useTripSettlements(tripId: string) {
  return useQuery({ queryKey: expensesKeys.settlements(tripId), queryFn: () => expensesApi.getTripSettlements(tripId) });
}

export function useMarkSettlementPaid(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (settlement: Settlement) => expensesApi.markSettlementPaid(tripId, settlement),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: expensesKeys.settlements(tripId) });
    },
  });
}

export function useConfirmSettlementPayment(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (settlementPaymentId: string) => expensesApi.confirmSettlementPayment(tripId, settlementPaymentId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: expensesKeys.settlements(tripId) });
    },
  });
}

export function useTripDashboard(tripId: string) {
  return useQuery({ queryKey: expensesKeys.dashboard(tripId), queryFn: () => expensesApi.getTripDashboard(tripId) });
}

export function useAuditLogs(tripId: string) {
  return useQuery({ queryKey: expensesKeys.auditLogs(tripId), queryFn: () => expensesApi.listAuditLogs(tripId) });
}
