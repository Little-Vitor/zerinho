import { useEffect, useRef, useState } from "react";
import {
  Alert,
  Avatar,
  Box,
  Button,
  Chip,
  CircularProgress,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Divider,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import HistoryIcon from "@mui/icons-material/History";
import ContentCopyIcon from "@mui/icons-material/ContentCopy";
import * as QRCode from "qrcode";
import { useInviteParticipant } from "../hooks/useTripsQueries";
import { useRecentInvitees } from "../hooks/useRecentInvitees";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";

export function InviteParticipantDialog({
  open,
  onClose,
  tripId,
}: {
  open: boolean;
  onClose: () => void;
  tripId: string;
}) {
  // Convite "aberto" (QR/link), gerado automaticamente ao abrir o diálogo — não exige e-mail.
  const openInvite = useInviteParticipant(tripId);
  // Convite por e-mail, disparado apenas quando o admin opcionalmente preenche e envia.
  const emailInvite = useInviteParticipant(tripId);

  const { invitees, isLoading: isLoadingInvitees } = useRecentInvitees();
  const [email, setEmail] = useState("");
  const [qrDataUrl, setQrDataUrl] = useState<string | null>(null);
  const [copied, setCopied] = useState(false);
  const hasRequestedOpenInvite = useRef(false);

  useEffect(() => {
    if (open && !hasRequestedOpenInvite.current) {
      hasRequestedOpenInvite.current = true;
      openInvite.mutate(undefined);
    }
    if (!open) {
      hasRequestedOpenInvite.current = false;
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [open]);

  const acceptUrl = openInvite.data
    ? `${window.location.origin}/invitations/accept?token=${openInvite.data.token}`
    : null;

  useEffect(() => {
    if (!acceptUrl) {
      setQrDataUrl(null);
      return;
    }
    QRCode.toDataURL(acceptUrl, { width: 220, margin: 1 }).then(setQrDataUrl);
  }, [acceptUrl]);

  const handleClose = () => {
    openInvite.reset();
    emailInvite.reset();
    setEmail("");
    setCopied(false);
    onClose();
  };

  const handleSubmitEmail = (event: React.FormEvent) => {
    event.preventDefault();
    if (!email.trim()) return;
    emailInvite.mutate(email);
  };

  const handleCopy = async () => {
    if (!acceptUrl) return;
    await navigator.clipboard.writeText(acceptUrl);
    setCopied(true);
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <DialogTitle>Convidar participante</DialogTitle>
      <DialogContent>
        <Stack spacing={2} sx={{ mt: 1 }}>
          {openInvite.isError && (
            <Alert severity="error">{getErrorMessage(openInvite.error)}</Alert>
          )}

          {openInvite.isPending && (
            <Stack spacing={1} sx={{ alignItems: "center", py: 2 }}>
              <CircularProgress size={28} />
              <Typography variant="body2" color="text.secondary">
                Gerando convite...
              </Typography>
            </Stack>
          )}

          {acceptUrl && (
            <Stack spacing={2} sx={{ alignItems: "center", textAlign: "center" }}>
              <Typography variant="body2" color="text.secondary">
                Peça para a pessoa escanear este QR Code com a câmera do celular, ou envie o link — ela vai
                direto para a tela de entrada no evento.
              </Typography>
              {qrDataUrl && (
                <Box component="img" src={qrDataUrl} alt="QR Code do convite" sx={{ width: 220, height: 220 }} />
              )}
              <Button variant="outlined" startIcon={<ContentCopyIcon />} onClick={handleCopy} fullWidth>
                {copied ? "Link copiado!" : "Copiar link do convite"}
              </Button>
            </Stack>
          )}

          <Divider>ou envie por e-mail</Divider>

          <form onSubmit={handleSubmitEmail}>
            <Stack spacing={2}>
              {emailInvite.isError && (
                <Alert severity="error">{getErrorMessage(emailInvite.error)}</Alert>
              )}

              {emailInvite.isSuccess && (
                <Alert severity="success">
                  Convite também enviado por e-mail para {emailInvite.data?.email}.
                </Alert>
              )}

              <TextField
                label="E-mail do convidado"
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                fullWidth
              />

              {!isLoadingInvitees && invitees.length > 0 && (
                <Stack spacing={1}>
                  <Stack direction="row" spacing={0.5} sx={{ alignItems: "center" }}>
                    <HistoryIcon fontSize="small" color="disabled" />
                    <Typography variant="caption" color="text.secondary">
                      Convidados recentemente por você
                    </Typography>
                  </Stack>
                  <Stack direction="row" spacing={1} sx={{ flexWrap: "wrap", gap: 1 }}>
                    {invitees.map((invitee) => (
                      <Chip
                        key={invitee.email}
                        avatar={
                          <Avatar src={invitee.avatarUrl ?? undefined}>
                            {(invitee.name ?? invitee.email)[0]?.toUpperCase()}
                          </Avatar>
                        }
                        label={invitee.name ?? invitee.email}
                        onClick={() => setEmail(invitee.email)}
                        variant={email === invitee.email ? "filled" : "outlined"}
                        color={email === invitee.email ? "primary" : "default"}
                      />
                    ))}
                  </Stack>
                </Stack>
              )}

              <Button
                type="submit"
                variant="contained"
                disabled={emailInvite.isPending || !email.trim()}
                fullWidth
              >
                {emailInvite.isPending ? "Enviando..." : "Enviar convite por e-mail"}
              </Button>
            </Stack>
          </form>
        </Stack>
      </DialogContent>
      <DialogActions>
        <Button onClick={handleClose}>Fechar</Button>
      </DialogActions>
    </Dialog>
  );
}
