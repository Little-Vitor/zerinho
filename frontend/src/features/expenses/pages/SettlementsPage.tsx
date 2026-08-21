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
  Divider,
  IconButton,
  Stack,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import ArrowRightAltIcon from "@mui/icons-material/ArrowRightAlt";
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

        <Stack spacing={3}>
          {transfers.length > 0 && (
            <Stack spacing={1.5}>
              <Typography variant="subtitle2" color="text.secondary" sx={{ fontWeight: 700 }}>
                A ACERTAR ({transfers.length})
              </Typography>
              <Stack spacing={1.5}>
                {transfers.map((settlement, index) => {
                  const isFromMe = settlement.fromUserId === user?.userId;
                  const isToMe = settlement.toUserId === user?.userId;
                  const roleColor = isFromMe ? "error" : isToMe ? "success" : "default";
                  const fromName = isFromMe ? "Você" : getName(settlement.fromUserId);
                  const toName = isToMe ? "Você" : getName(settlement.toUserId);

                  return (
                    <Card
                      key={`transfer-${index}`}
                      variant="outlined"
                      sx={{ borderColor: isFromMe ? "error.main" : isToMe ? "success.main" : "divider" }}
                    >
                      <CardContent>
                        {(isFromMe || isToMe) && (
                          <Chip
                            label={isFromMe ? "Você deve" : "Você vai receber"}
                            size="small"
                            color={roleColor}
                            sx={{ fontWeight: 700, mb: 1.5 }}
                          />
                        )}

                        <Stack
                          direction="row"
                          spacing={1}
                          sx={{ alignItems: "center", justifyContent: "center", flexWrap: "wrap" }}
                        >
                          <Stack spacing={0.5} sx={{ alignItems: "center", minWidth: 72 }}>
                            <Avatar src={getAvatarUrl(settlement.fromUserId) ?? undefined} sx={{ width: 40, height: 40 }}>
                              {fromName[0]?.toUpperCase()}
                            </Avatar>
                            <Typography variant="body2" sx={{ fontWeight: isFromMe ? 700 : 400, textAlign: "center" }}>
                              {fromName}
                            </Typography>
                          </Stack>

                          <ArrowRightAltIcon color="action" sx={{ mx: 1 }} />

                          <Stack spacing={0.5} sx={{ alignItems: "center", minWidth: 72 }}>
                            <Avatar src={getAvatarUrl(settlement.toUserId) ?? undefined} sx={{ width: 40, height: 40 }}>
                              {toName[0]?.toUpperCase()}
                            </Avatar>
                            <Typography variant="body2" sx={{ fontWeight: isToMe ? 700 : 400, textAlign: "center" }}>
                              {toName}
                            </Typography>
                          </Stack>
                        </Stack>

                        <Typography
                          variant="h5"
                          sx={{
                            fontWeight: 800,
                            textAlign: "center",
                            mt: 1.5,
                            color: isFromMe ? "error.main" : isToMe ? "success.main" : "text.primary",
                          }}
                        >
                          {formatCurrency(settlement.amount, trip.currency)}
                        </Typography>

                        <Divider sx={{ my: 1.5 }} />

                        <Stack direction="row" spacing={1} sx={{ justifyContent: "center", flexWrap: "wrap" }}>
                          {isFromMe && getPixKey(settlement.toUserId) && (
                            <Button
                              size="small"
                              variant="outlined"
                              startIcon={<QrCodeIcon />}
                              onClick={() => setPixDialogTarget({ userId: settlement.toUserId, amount: settlement.amount })}
                            >
                              Pagar com Pix
                            </Button>
                          )}
                          <Button
                            size="small"
                            variant="contained"
                            onClick={() => markPaid.mutate(settlement)}
                            disabled={markPaid.isPending}
                          >
                            Marcar como pago
                          </Button>
                        </Stack>

                        {isFromMe && !getPixKey(settlement.toUserId) && (
                          <Typography variant="caption" color="text.secondary" sx={{ display: "block", mt: 1, textAlign: "center" }}>
                            Não foi possível gerar o QR Code do Pix porque {getName(settlement.toUserId)} ainda não
                            cadastrou uma chave Pix.
                          </Typography>
                        )}
                      </CardContent>
                    </Card>
                  );
                })}
              </Stack>
            </Stack>
          )}

          {pendingConfirmations.length > 0 && (
            <Stack spacing={1.5}>
              <Typography variant="subtitle2" color="text.secondary" sx={{ fontWeight: 700 }}>
                AGUARDANDO CONFIRMAÇÃO ({pendingConfirmations.length})
              </Typography>
              <Stack spacing={1.5}>
                {pendingConfirmations.map((payment) => {
                  const isReceiver = payment.toUserId === user?.userId;
                  const isPayer = payment.fromUserId === user?.userId;
                  const fromName = isPayer ? "Você" : getName(payment.fromUserId);
                  const toName = isReceiver ? "Você" : getName(payment.toUserId);

                  return (
                    <Card key={payment.id} variant="outlined" sx={{ borderColor: "info.main" }}>
                      <CardContent>
                        <Chip
                          icon={<HourglassEmptyIcon />}
                          label={isReceiver ? "Aguardando você confirmar" : "Aguardando confirmação"}
                          size="small"
                          color="info"
                          sx={{ fontWeight: 700, mb: 1.5 }}
                        />

                        <Stack
                          direction="row"
                          spacing={1}
                          sx={{ alignItems: "center", justifyContent: "center", flexWrap: "wrap" }}
                        >
                          <Stack spacing={0.5} sx={{ alignItems: "center", minWidth: 72 }}>
                            <Avatar src={getAvatarUrl(payment.fromUserId) ?? undefined} sx={{ width: 40, height: 40 }}>
                              {fromName[0]?.toUpperCase()}
                            </Avatar>
                            <Typography variant="body2" sx={{ fontWeight: isPayer ? 700 : 400, textAlign: "center" }}>
                              {fromName}
                            </Typography>
                          </Stack>

                          <ArrowRightAltIcon color="action" sx={{ mx: 1 }} />

                          <Stack spacing={0.5} sx={{ alignItems: "center", minWidth: 72 }}>
                            <Avatar src={getAvatarUrl(payment.toUserId) ?? undefined} sx={{ width: 40, height: 40 }}>
                              {toName[0]?.toUpperCase()}
                            </Avatar>
                            <Typography variant="body2" sx={{ fontWeight: isReceiver ? 700 : 400, textAlign: "center" }}>
                              {toName}
                            </Typography>
                          </Stack>
                        </Stack>

                        <Typography variant="h5" sx={{ fontWeight: 800, textAlign: "center", mt: 1.5, color: "info.main" }}>
                          {formatCurrency(payment.amount, trip.currency)}
                        </Typography>

                        <Typography variant="caption" color="text.secondary" sx={{ display: "block", mt: 1.5, textAlign: "center" }}>
                          {isReceiver
                            ? "A outra pessoa marcou este pagamento como feito — confirme quando você receber."
                            : `Aguardando ${getName(payment.toUserId)} confirmar o recebimento.`}
                        </Typography>

                        {isReceiver && (
                          <Stack direction="row" sx={{ justifyContent: "center", mt: 1.5 }}>
                            <Button
                              size="small"
                              variant="contained"
                              color="info"
                              onClick={() => confirmPayment.mutate(payment.id)}
                              disabled={confirmPayment.isPending}
                            >
                              Confirmar recebimento
                            </Button>
                          </Stack>
                        )}
                      </CardContent>
                    </Card>
                  );
                })}
              </Stack>
            </Stack>
          )}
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
