import { useState } from "react";
import {
  Alert,
  Avatar,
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

  const handleClose = () => {
    inviteParticipant.reset();
    setEmail("");
    onClose();
  };

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    inviteParticipant.mutate(email);
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <DialogTitle>Convidar participante</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {inviteParticipant.isError && <Alert severity="error">{getErrorMessage(inviteParticipant.error)}</Alert>}
            {inviteParticipant.isSuccess && (
              <Alert severity="success">Convite enviado para {inviteParticipant.data.email}.</Alert>
            )}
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
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Fechar</Button>
          <Button type="submit" variant="contained" disabled={inviteParticipant.isPending}>
            {inviteParticipant.isPending ? "Enviando..." : "Enviar convite"}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
