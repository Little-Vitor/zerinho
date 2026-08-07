import { isAxiosError } from "axios";

/** Verdadeiro quando a falha é por ausência de conexão (sem resposta do servidor), não um erro de negócio. */
export function isOfflineError(error: unknown): boolean {
  return !navigator.onLine && isAxiosError(error) && !error.response;
}
