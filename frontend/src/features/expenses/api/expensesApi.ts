import { expenseApiClient } from "../../../shared/api/axiosInstance";
import type { Attachment, Category, Expense } from "../../../types/expense";
import type { PendingConfirmation, Settlement, SettlementsResult } from "../../../types/settlement";
import type { AuditLog, Dashboard } from "../../../types/dashboard";

export interface ExpensePayload {
  name: string;
  description?: string;
  amount: number;
  expenseDate: string;
  location?: string;
  categoryId: string;
  paidBy: string;
  participantUserIds: string[];
  restrictEditToCreator: boolean;
}

export async function listExpensesByTrip(tripId: string): Promise<Expense[]> {
  const { data } = await expenseApiClient.get<Expense[]>(`/trips/${tripId}/expenses`);
  return data;
}

export async function getExpenseById(expenseId: string): Promise<Expense> {
  const { data } = await expenseApiClient.get<Expense>(`/expenses/${expenseId}`);
  return data;
}

export async function createExpense(tripId: string, payload: ExpensePayload): Promise<Expense> {
  const { data } = await expenseApiClient.post<Expense>(`/trips/${tripId}/expenses`, payload);
  return data;
}

export async function updateExpense(expenseId: string, payload: ExpensePayload): Promise<Expense> {
  const { data } = await expenseApiClient.put<Expense>(`/expenses/${expenseId}`, payload);
  return data;
}

export async function deleteExpense(expenseId: string): Promise<void> {
  await expenseApiClient.delete(`/expenses/${expenseId}`);
}

export async function listCategories(tripId: string): Promise<Category[]> {
  const { data } = await expenseApiClient.get<Category[]>(`/trips/${tripId}/categories`);
  return data;
}

export async function createCategory(tripId: string, name: string, icon: string, color: string): Promise<Category> {
  const { data } = await expenseApiClient.post<Category>(`/trips/${tripId}/categories`, { name, icon, color });
  return data;
}

export async function listAttachments(expenseId: string): Promise<Attachment[]> {
  const { data } = await expenseApiClient.get<Attachment[]>(`/expenses/${expenseId}/attachments`);
  return data;
}

export async function uploadAttachment(expenseId: string, file: File): Promise<Attachment> {
  const formData = new FormData();
  formData.append("file", file);
  const { data } = await expenseApiClient.post<Attachment>(`/expenses/${expenseId}/attachments`, formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return data;
}

export async function getTripSettlements(tripId: string): Promise<SettlementsResult> {
  const { data } = await expenseApiClient.get<SettlementsResult>(`/trips/${tripId}/settlements`);
  return data;
}

export async function markSettlementPaid(tripId: string, settlement: Settlement): Promise<PendingConfirmation> {
  const { data } = await expenseApiClient.post<PendingConfirmation>(`/trips/${tripId}/settlements/mark-paid`, settlement);
  return data;
}

export async function confirmSettlementPayment(tripId: string, settlementPaymentId: string): Promise<PendingConfirmation> {
  const { data } = await expenseApiClient.post<PendingConfirmation>(
    `/trips/${tripId}/settlements/${settlementPaymentId}/confirm`,
  );
  return data;
}

export async function getTripDashboard(tripId: string): Promise<Dashboard> {
  const { data } = await expenseApiClient.get<Dashboard>(`/trips/${tripId}/dashboard`);
  return data;
}

export async function listAuditLogs(tripId: string): Promise<AuditLog[]> {
  const { data } = await expenseApiClient.get<AuditLog[]>(`/trips/${tripId}/audit-logs`);
  return data;
}
