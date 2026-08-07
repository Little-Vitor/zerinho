import { useEffect, useState } from "react";
import { Alert, Button, CircularProgress, Container, Stack, Typography } from "@mui/material";
import { useNavigate, useSearchParams } from "react-router-dom";
import { useQueryClient } from "@tanstack/react-query";
import * as tripsApi from "../api/tripsApi";
import { useAuth } from "../../auth/hooks/AuthContext";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { notificationsKey } from "../../notifications/hooks/useNotificationsQueries";

const requestedTokens = new Set<string>();

type State = { status: "idle" } | { status: "pending" } | { status: "error"; error: unknown };

export function AcceptInvitationPage() {
  const [searchParams] = useSearchParams();
  const token = searchParams.get("token") ?? "";
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const { isAuthenticated } = useAuth();
  const [state, setState] = useState<State>({ status: "idle" });

  useEffect(() => {
    if (isAuthenticated && token && !requestedTokens.has(token)) {
      requestedTokens.add(token);
      setState({ status: "pending" });
      tripsApi
        .notifyInvitation(token)
        .then(() => {
          queryClient.invalidateQueries({ queryKey: notificationsKey });
          navigate("/", { replace: true });
        })
        .catch((error) => {
          requestedTokens.delete(token);
          setState({ status: "error", error });
        });
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isAuthenticated, token]);

  if (!isAuthenticated) {
    const redirectTarget = `/invitations/accept?token=${token}`;
    return (
      <Container maxWidth="sm" sx={{ py: 6 }}>
        <Stack spacing={2}>
          <Alert severity="info">Entre ou crie uma conta para aceitar o convite.</Alert>
          <Button
            variant="contained"
            onClick={() => navigate(`/login?redirect=${encodeURIComponent(redirectTarget)}`)}
          >
            Ir para o login
          </Button>
          <Button
            variant="outlined"
            onClick={() => navigate(`/register?redirect=${encodeURIComponent(redirectTarget)}`)}
          >
            Criar conta
          </Button>
        </Stack>
      </Container>
    );
  }

  return (
    <Container maxWidth="sm" sx={{ py: 6 }}>
      <Stack spacing={2} sx={{ alignItems: "center" }}>
        {(state.status === "idle" || state.status === "pending") && (
          <>
            <CircularProgress />
            <Typography color="text.secondary">Confirmando seu convite...</Typography>
          </>
        )}
        {state.status === "error" && (
          <>
            <Alert severity="error" sx={{ width: "100%" }}>
              {getErrorMessage(state.error)}
            </Alert>
            <Button variant="contained" onClick={() => navigate("/")}>
              Ir para o início
            </Button>
          </>
        )}
      </Stack>
    </Container>
  );
}
