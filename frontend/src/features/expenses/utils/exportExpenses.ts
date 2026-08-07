import jsPDF from "jspdf";
import autoTable from "jspdf-autotable";
import type { Expense } from "../../../types/expense";
import { formatDateOnly } from "../../../shared/utils/formatDate";

function formatCurrency(amount: number, currency: string) {
  return new Intl.NumberFormat("pt-BR", { style: "currency", currency }).format(amount);
}

function buildRows(expenses: Expense[], currency: string) {
  return expenses.map((e) => [
    e.name,
    formatDateOnly(e.expenseDate),
    formatCurrency(e.amount, currency),
    e.paidBy,
    String(e.participants.length),
  ]);
}

export function exportExpensesToPdf(tripName: string, expenses: Expense[], currency: string) {
  const doc = new jsPDF();
  doc.setFontSize(14);
  doc.text(`Despesas — ${tripName}`, 14, 16);

  autoTable(doc, {
    startY: 22,
    head: [["Nome", "Data", "Valor", "Pago por", "Participantes"]],
    body: buildRows(expenses, currency),
  });

  doc.save(`despesas-${tripName}.pdf`);
}

function escapeCsvField(value: string): string {
  if (value.includes(",") || value.includes('"') || value.includes("\n")) {
    return `"${value.replace(/"/g, '""')}"`;
  }
  return value;
}

export function exportExpensesToCsv(tripName: string, expenses: Expense[], currency: string) {
  const header = ["Nome", "Data", "Valor", "Pago por", "Participantes"];
  const rows = buildRows(expenses, currency);

  const csvContent = [header, ...rows]
    .map((row) => row.map((field) => escapeCsvField(field)).join(","))
    .join("\n");

  const blob = new Blob([`﻿${csvContent}`], { type: "text/csv;charset=utf-8;" });
  const url = URL.createObjectURL(blob);
  const link = document.createElement("a");
  link.href = url;
  link.download = `despesas-${tripName}.csv`;
  link.click();
  URL.revokeObjectURL(url);
}
