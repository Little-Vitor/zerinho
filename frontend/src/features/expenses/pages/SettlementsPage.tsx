import { useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Alert,
  AppBar,
  Avatar,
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
import HourglassEmptyIcon from "@mui/icons-material/HourglassEmpty";
import { useTrip } from "../../trips/hooks/useTripsQueries";
import { useConfirmSettlementPayment, useMarkSettlementPaid, useTripSettlements } from "../hooks/useExpensesQueries";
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
  const { data: settlementsResult, isLoading } = useTripSettlements(tripId ?? "");
  const markPaid = useMarkSettlementPaid(tripId ?? "");
  const confirmPayment = useConfirmSettlementPayment(tripId ?? "");
  const transfers = settlementsResult?.transfers ?? [];
  const pendingConfirmations = settlementsResult?.pendingConfirmations ?? [];
  const { getName, getPixKey, getAvatarUrl } = useUserNames([
    ...transfers.flatMap((s) => [s.fromUserId, s.toUserId]),
    ...pendingConfirmations.flatMap((p) => [p.fromUserId, p.toUserId]),
  ]);
  const [pixDialogTarget, setPixDialogTarget] = useState<{ userId: string; amount: number } | null>(null);

  if (!tripId || !trip) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 10 }}>
        <CircularProgress />
      </Box>
    );
  }

  const nothingPending = transfers.length === 0 && pendingConfirmations.length === 0;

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
        {confirmPayment.isError && <Alert severity="error" sx={{ mb: 2 }}>{getErrorMessage(confirmPayment.error)}</Alert>}

        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        {!isLoading && nothingPending && (
          <Alert severity="success">Todas as contas estão zeradas — ninguém deve nada.</Alert>
        )}

        <Stack spacing={2}>
          {transfers.map((settlement, index) => {
            const isFromMe = settlement.fromUserId === user?.userId;
            return (
              <Card key={`transfer-${index}`} variant="outlined">
                <CardContent>
                  <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }}>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Avatar src={getAvatarUrl(settlement.fromUserId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                        {(isFromMe ? "Você" : getName(settlement.fromUserId))[0]?.toUpperCase()}
                      </Avatar>
                      <Typography variant="body2">
                        {isFromMe ? "Você" : getName(settlement.fromUserId)}
                      </Typography>
                      <ArrowForwardIcon fontSize="small" color="action" />
                      <Avatar src={getAvatarUrl(settlement.toUserId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                        {(settlement.toUserId === user?.userId ? "Você" : getName(settlement.toUserId))[0]?.toUpperCase()}
                      </Avatar>
                      <Typography variant="body2">
                        {settlement.toUserId === user?.userId ? "Você" : getName(settlement.toUserId)}
                      </Typography>
                    </Stack>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Chip label={formatCurrency(settlement.amount, trip.currency)} size="small" color="warning" />
                      {isFromMe && getPixKey(settlement.toUserId) && (
                        <Button
                          size="small"
                          startIcon={<QrCodeIcon />}
                          onClick={() => setPixDialogTarget({ userId: settlement.toUserId, amount: settlement.amount })}
                        >
                          Pagar com Pix
                        </Button>
                      )}
                      <Button size="small" onClick={() => markPaid.mutate(settlement)} disabled={markPaid.isPending}>
                        Marcar como pago
                      </Button>
                    </Stack>
                  </Stack>
                  {isFromMe && !getPixKey(settlement.toUserId) && (
                    <Typography variant="caption" color="text.secondary" sx={{ display: "block", mt: 1 }}>
                      Não foi possível gerar o QR Code do Pix porque {getName(settlement.toUserId)} ainda não
                      cadastrou uma chave Pix.
                    </Typography>
                  )}
                </CardContent>
              </Card>
            );
          })}

          {pendingConfirmations.map((payment) => {
            const isReceiver = payment.toUserId === user?.userId;
            const isPayer = payment.fromUserId === user?.userId;
            return (
              <Card key={payment.id} variant="outlined" sx={{ borderColor: "info.main" }}>
                <CardContent>
                  <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }}>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Avatar src={getAvatarUrl(payment.fromUserId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                        {(isPayer ? "Você" : getName(payment.fromUserId))[0]?.toUpperCase()}
                      </Avatar>
                      <Typography variant="body2">{isPayer ? "Você" : getName(payment.fromUserId)}</Typography>
                      <ArrowForwardIcon fontSize="small" color="action" />
                      <Avatar src={getAvatarUrl(payment.toUserId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                        {(isReceiver ? "Você" : getName(payment.toUserId))[0]?.toUpperCase()}
                      </Avatar>
                      <Typography variant="body2">{isReceiver ? "Você" : getName(payment.toUserId)}</Typography>
                    </Stack>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Chip
                        icon={<HourglassEmptyIcon />}
                        label={formatCurrency(payment.amount, trip.currency)}
                        size="small"
                        color="info"
                      />
                      {isReceiver && (
                        <Button
                          size="small"
                          variant="contained"
                          onClick={() => confirmPayment.mutate(payment.id)}
                          disabled={confirmPayment.isPending}
                        >
                          Confirmar recebimento
                        </Button>
                      )}
                    </Stack>
                  </Stack>
                  <Typography variant="caption" color="text.secondary" sx={{ display: "block", mt: 1 }}>
                    {isReceiver
                      ? "A outra pessoa marcou este pagamento como feito — confirme quando você receber."
                      : `Aguardando ${getName(payment.toUserId)} confirmar o recebimento.`}
                  </Typography>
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
