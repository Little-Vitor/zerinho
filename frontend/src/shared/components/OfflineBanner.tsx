import { useEffect, useState } from "react";
import { Alert, Snackbar } from "@mui/material";
import { useQueryClient } from "@tanstack/react-query";
import { useOnlineStatus } from "../hooks/useOnlineStatus";

export function OfflineBanner() {
  const isOnline = useOnlineStatus();
  const queryClient = useQueryClient();
  const [showReconnected, setShowReconnected] = useState(false);

  useEffect(() => {
    if (!isOnline) return;

    setShowReconnected(true);
    // Dá tempo para o navegador reenviar as requisições enfileiradas (Background Sync)
    // antes de recarregar os dados da tela.
    const timeout = setTimeout(() => {
      queryClient.invalidateQueries();
    }, 3000);

    const hideTimeout = setTimeout(() => setShowReconnected(false), 5000);

    return () => {
      clearTimeout(timeout);
      clearTimeout(hideTimeout);
    };
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isOnline]);

  return (
    <>
      <Snackbar open={!isOnline} anchorOrigin={{ vertical: "bottom", horizontal: "center" }}>
        <Alert severity="warning" variant="filled" sx={{ width: "100%" }}>
          Você está offline. Despesas registradas agora serão sincronizadas automaticamente quando a conexão voltar.
        </Alert>
      </Snackbar>
      <Snackbar
        open={isOnline && showReconnected}
        anchorOrigin={{ vertical: "bottom", horizontal: "center" }}
        autoHideDuration={5000}
        onClose={() => setShowReconnected(false)}
      >
        <Alert severity="success" variant="filled" sx={{ width: "100%" }}>
          Conexão recuperada — sincronizando alterações pendentes...
        </Alert>
      </Snackbar>
    </>
  );
}
