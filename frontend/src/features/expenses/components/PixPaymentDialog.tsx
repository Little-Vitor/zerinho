import { useEffect, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import ContentCopyIcon from "@mui/icons-material/ContentCopy";
import * as QRCode from "qrcode";
import { buildPixCode } from "../../../shared/utils/pixCode";

export function PixPaymentDialog({
  open,
  onClose,
  pixKey,
  receiverName,
  amount,
}: {
  open: boolean;
  onClose: () => void;
  pixKey: string;
  receiverName: string;
  amount: number;
}) {
  const [qrDataUrl, setQrDataUrl] = useState<string | null>(null);
  const [copied, setCopied] = useState(false);

  const pixCode = buildPixCode({ pixKey, receiverName, amount });

  useEffect(() => {
    if (!open) return;
    setCopied(false);
    QRCode.toDataURL(pixCode, { width: 240, margin: 1 }).then(setQrDataUrl);
  }, [open, pixCode]);

  const handleCopy = async () => {
    await navigator.clipboard.writeText(pixCode);
    setCopied(true);
  };

  return (
    <Dialog open={open} onClose={onClose} fullWidth maxWidth="xs">
      <DialogTitle>Pagar com Pix</DialogTitle>
      <DialogContent>
        <Stack spacing={2} sx={{ alignItems: "center", textAlign: "center" }}>
          <Typography variant="body2" color="text.secondary">
            Escaneie o QR Code ou copie o código Pix para pagar{" "}
            <strong>{receiverName}</strong>.
          </Typography>

          {qrDataUrl && (
            <Box component="img" src={qrDataUrl} alt="QR Code Pix" sx={{ width: 240, height: 240 }} />
          )}

          <TextField
            value={pixCode}
            fullWidth
            multiline
            minRows={3}
            slotProps={{ input: { readOnly: true, sx: { fontSize: 12, fontFamily: "monospace" } } }}
          />

          <Button
            variant="outlined"
            startIcon={<ContentCopyIcon />}
            onClick={handleCopy}
            fullWidth
          >
            {copied ? "Código copiado!" : "Copiar código Pix"}
          </Button>

          <Alert severity="warning" sx={{ textAlign: "left" }}>
            Depois de pagar, volte aqui e clique em <strong>"Marcar como pago"</strong> — o
            aplicativo não confirma o pagamento automaticamente.
          </Alert>
        </Stack>
      </DialogContent>
      <DialogActions>
        <Button onClick={onClose}>Fechar</Button>
      </DialogActions>
    </Dialog>
  );
}
