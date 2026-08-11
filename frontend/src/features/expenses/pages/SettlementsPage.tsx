import { useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Alert,
  AppBar,
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  Container,
  IconButton,
  Stack,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import ArrowForwardIcon from "@mui/icons-material/ArrowForward";
import QrCodeIcon from "@mui/icons-material/QrCode";
import { useTrip } from "../../trips/hooks/useTripsQueries";
import { useMarkSettlementPaid, useTripSettlements } from "../hooks/useExpensesQueries";
import { useAuth } from "../../auth/hooks/AuthContext";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { useUserNames } from "../../users/hooks/useUserNames";
import { PixPaymentDialog } from "../components/PixPaymentDialog";

function formatCurrency(amount: number, currency: string) {
  return new Intl.NumberFormat("pt-BR", { style: "currency", currency }).format(amount);
}

export function SettlementsPage() {
  const { tripId } = useParams<{ tripId: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();
  const { data: trip } = useTrip(tripId);
  const { data: settlements, isLoading } = useTripSettlements(tripId ?? "");
  const markPaid = useMarkSettlementPaid(tripId ?? "");
  const { getName, getPixKey } = useUserNames(settlements?.flatMap((s) => [s.fromUserId, s.toUserId]) ?? []);
  const [pixDialogTarget, setPixDialogTarget] = useState<{ userId: string; amount: number } | null>(null);

  if (!tripId || !trip) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 10 }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar>
          <IconButton edge="start" onClick={() => navigate(`/trips/${tripId}`)} sx={{ mr: 1 }}>
            <ArrowBackIcon />
          </IconButton>
          <Typography variant="h6" sx={{ fontWeight: 700, flexGrow: 1 }}>
            Acerto de contas — {trip.name}
          </Typography>
          <ThemeToggleButton />
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 4 }}>
        {markPaid.isError && <Alert severity="error" sx={{ mb: 2 }}>{getErrorMessage(markPaid.error)}</Alert>}

        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        {!isLoading && settlements?.length === 0 && (
          <Alert severity="success">Todas as contas estão zeradas — ninguém deve nada.</Alert>
        )}

        <Stack spacing={2}>
          {settlements?.map((settlement, index) => {
            const isFromMe = settlement.fromUserId === user?.userId;
            return (
              <Card key={index} variant="outlined">
                <CardContent>
                  <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }}>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Typography variant="body2">
                        {isFromMe ? "Você" : getName(settlement.fromUserId)}
                      </Typography>
                      <ArrowForwardIcon fontSize="small" color="action" />
                      <Typography variant="body2">
                        {settlement.toUserId === user?.userId ? "Você" : getName(settlement.toUserId)}
                      </Typography>
                    </Stack>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Chip
                        label={formatCurrency(settlement.amount, trip.currency)}
                        size="small"
                        color={settlement.paid ? "success" : "warning"}
                      />
                      {!settlement.paid && isFromMe && getPixKey(settlement.toUserId) && (
                        <Button
                          size="small"
                          startIcon={<QrCodeIcon />}
                          onClick={() => setPixDialogTarget({ userId: settlement.toUserId, amount: settlement.amount })}
                        >
                          Pagar com Pix
                        </Button>
                      )}
                      {!settlement.paid && (
                        <Button size="small" onClick={() => markPaid.mutate(settlement)} disabled={markPaid.isPending}>
                          Marcar como pago
                        </Button>
                      )}
                    </Stack>
                  </Stack>
                  {!settlement.paid && isFromMe && !getPixKey(settlement.toUserId) && (
                    <Typography variant="caption" color="text.secondary" sx={{ display: "block", mt: 1 }}>
                      Não foi possível gerar o QR Code do Pix porque {getName(settlement.toUserId)} ainda não
                      cadastrou uma chave Pix.
                    </Typography>
                  )}
                </CardContent>
              </Card>
            );
          })}
        </Stack>
      </Container>

      {pixDialogTarget && (
        <PixPaymentDialog
          open
          onClose={() => setPixDialogTarget(null)}
          pixKey={getPixKey(pixDialogTarget.userId) ?? ""}
          receiverName={getName(pixDialogTarget.userId)}
          amount={pixDialogTarget.amount}
        />
      )}
    </Box>
  );
}
