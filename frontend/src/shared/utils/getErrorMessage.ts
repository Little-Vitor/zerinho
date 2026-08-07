import { isAxiosError } from "axios";

export function getErrorMessage(error: unknown, fallback = "Ocorreu um erro inesperado."): string {
  if (isAxiosError(error)) {
    const data = error.response?.data as { error?: string } | undefined;
    if (data?.error) return data.error;
  }
  return fallback;
}
