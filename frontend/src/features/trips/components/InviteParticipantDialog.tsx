import { useEffect, useState } from "react";
import {
  Alert,
  Avatar,
  Box,
  Button,
  Chip,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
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
  const inviteParticipant = useInviteParticipant(tripId);
  const { invitees, isLoading: isLoadingInvitees } = useRecentInvitees();
  const [email, setEmail] = useState("");
  const [qrDataUrl, setQrDataUrl] = useState<string | null>(null);
  const [copied, setCopied] = useState(false);

  const acceptUrl = inviteParticipant.data
    ? `${window.location.origin}/invitations/accept?token=${inviteParticipant.data.token}`
    : null;

  useEffect(() => {
    if (!acceptUrl) {
      setQrDataUrl(null);
      return;
    }
    QRCode.toDataURL(acceptUrl, { width: 220, margin: 1 }).then(setQrDataUrl);
  }, [acceptUrl]);

  const handleClose = () => {
    inviteParticipant.reset();
    setEmail("");
    setCopied(false);
    onClose();
  };

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    setCopied(false);
    inviteParticipant.mutate(email);
  };

  const handleCopy = async () => {
    if (!acceptUrl) return;
    await navigator.clipboard.writeText(acceptUrl);
    setCopied(true);
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <DialogTitle>Convidar participante</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {inviteParticipant.isError && <Alert severity="error">{getErrorMessage(inviteParticipant.error)}</Alert>}

            {acceptUrl ? (
              <Stack spacing={2} sx={{ alignItems: "center", textAlign: "center" }}>
                <Alert severity="success" sx={{ width: "100%" }}>
                  Convite criado para {inviteParticipant.data?.email}.
                </Alert>
                <Typography variant="body2" color="text.secondary">
                  Peça para a pessoa escanear este QR Code com a câmera do celular — ela vai direto para a
                  tela de entrada no evento (também recebeu por e-mail).
                </Typography>
                {qrDataUrl && <Box component="img" src={qrDataUrl} alt="QR Code do convite" sx={{ width: 220, height: 220 }} />}
                <Button variant="outlined" startIcon={<ContentCopyIcon />} onClick={handleCopy} fullWidth>
                  {copied ? "Link copiado!" : "Copiar link do convite"}
                </Button>
              </Stack>
            ) : (
              <>
                <TextField
                  label="E-mail do convidado"
                  type="email"
                  value={email}
                  onChange={(e) => setEmail(e.target.value)}
                  required
                  autoFocus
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
                          avatar={<Avatar>{(invitee.name ?? invitee.email)[0]?.toUpperCase()}</Avatar>}
                          label={invitee.name ?? invitee.email}
                          onClick={() => setEmail(invitee.email)}
                          variant={email === invitee.email ? "filled" : "outlined"}
                          color={email === invitee.email ? "primary" : "default"}
                        />
                      ))}
                    </Stack>
                  </Stack>
                )}
              </>
            )}
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Fechar</Button>
          {!acceptUrl && (
            <Button type="submit" variant="contained" disabled={inviteParticipant.isPending}>
              {inviteParticipant.isPending ? "Enviando..." : "Enviar convite"}
            </Button>
          )}
        </DialogActions>
      </form>
    </Dialog>
  );
}
