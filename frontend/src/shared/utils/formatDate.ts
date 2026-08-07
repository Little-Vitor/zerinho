/** Formata uma string de data no formato "YYYY-MM-DD" sem conversão de fuso horário. */
export function formatDateOnly(dateOnly: string): string {
  const [year, month, day] = dateOnly.slice(0, 10).split("-");
  return `${day}/${month}/${year}`;
}
