import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  Alert,
  AppBar,
  Box,
  Button,
  CircularProgress,
  Container,
  IconButton,
  Paper,
  Stack,
  TextField,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import WarningAmberIcon from "@mui/icons-material/WarningAmber";
import { useMyProfile, useUpdateMyProfile } from "../hooks/useMyProfile";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { validatePixKeyFormat } from "../../../shared/utils/pixKeyValidation";

export function ProfilePage() {
  const navigate = useNavigate();
  const { data: profile, isLoading } = useMyProfile();
  const updateProfile = useUpdateMyProfile();
  const [name, setName] = useState("");
  const [pixKey, setPixKey] = useState("");
  const [pixTouched, setPixTouched] = useState(false);

  useEffect(() => {
    if (profile) {
      setName(profile.name);
      setPixKey(profile.pixKey ?? "");
    }
  }, [profile]);

  const pixIsEmpty = pixKey.trim() === "";
  const pixValidation = pixIsEmpty ? null : validatePixKeyFormat(pixKey);
  const pixHasFormatError = pixTouched && pixValidation !== null && !pixValidation.valid;
  const highlightMissingPix = !pixIsEmpty ? false : profile ? !profile.pixKey : false;

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    setPixTouched(true);
    if (!pixIsEmpty && !validatePixKeyFormat(pixKey).valid) {
      return;
    }
    updateProfile.mutate({ name, avatarUrl: profile?.avatarUrl, pixKey: pixKey || null });
  };

  if (isLoading) {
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
          <IconButton edge="start" onClick={() => navigate("/")} sx={{ mr: 1 }}>
            <ArrowBackIcon />
          </IconButton>
          <Typography variant="h6" sx={{ fontWeight: 700, flexGrow: 1 }}>
            Meu perfil
          </Typography>
          <ThemeToggleButton />
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 4 }}>
        <form onSubmit={handleSubmit}>
          <Stack spacing={3}>
            {updateProfile.isSuccess && <Alert severity="success">Perfil atualizado.</Alert>}
            {updateProfile.isError && <Alert severity="error">{getErrorMessage(updateProfile.error)}</Alert>}

            <TextField label="Nome" value={name} onChange={(e) => setName(e.target.value)} required fullWidth />

            <TextField
              label="E-mail"
              value={profile?.email ?? ""}
              disabled
              fullWidth
              helperText="O e-mail não pode ser alterado."
            />

            <Paper
              variant="outlined"
              sx={{
                p: 2,
                borderColor: highlightMissingPix || pixHasFormatError ? "error.main" : undefined,
                borderWidth: highlightMissingPix || pixHasFormatError ? 2 : 1,
              }}
            >
              <Stack spacing={1.5}>
                {highlightMissingPix && (
                  <Stack direction="row" spacing={1} sx={{ alignItems: "center", color: "error.main" }}>
                    <WarningAmberIcon fontSize="small" />
                    <Typography variant="body2" sx={{ fontWeight: 600 }}>
                      Você ainda não cadastrou uma chave Pix.
                    </Typography>
                  </Stack>
                )}
                <TextField
                  label="Chave Pix"
                  value={pixKey}
                  onChange={(e) => setPixKey(e.target.value)}
                  onBlur={() => setPixTouched(true)}
                  fullWidth
                  error={pixHasFormatError}
                  placeholder="CPF, CNPJ, e-mail, telefone ou chave aleatória"
                  helperText={
                    pixHasFormatError
                      ? "Essa chave não parece válida — confira o CPF/CNPJ ou o formato digitado."
                      : "Usada para gerar o QR Code de pagamento quando alguém te deve dinheiro em um evento."
                  }
                />
              </Stack>
            </Paper>

            <Button type="submit" variant="contained" disabled={updateProfile.isPending}>
              {updateProfile.isPending ? "Salvando..." : "Salvar"}
            </Button>
          </Stack>
        </form>
      </Container>
    </Box>
  );
}
