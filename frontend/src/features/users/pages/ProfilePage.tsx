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
  Stack,
  TextField,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import { useMyProfile, useUpdateMyProfile } from "../hooks/useMyProfile";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";

export function ProfilePage() {
  const navigate = useNavigate();
  const { data: profile, isLoading } = useMyProfile();
  const updateProfile = useUpdateMyProfile();
  const [name, setName] = useState("");
  const [pixKey, setPixKey] = useState("");

  useEffect(() => {
    if (profile) {
      setName(profile.name);
      setPixKey(profile.pixKey ?? "");
    }
  }, [profile]);

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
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

            <TextField
              label="Chave Pix"
              value={pixKey}
              onChange={(e) => setPixKey(e.target.value)}
              fullWidth
              placeholder="CPF, e-mail, telefone ou chave aleatória"
              helperText="Usada para gerar o QR Code de pagamento quando alguém te deve dinheiro em um evento."
            />

            <Button type="submit" variant="contained" disabled={updateProfile.isPending}>
              {updateProfile.isPending ? "Salvando..." : "Salvar"}
            </Button>
          </Stack>
        </form>
      </Container>
    </Box>
  );
}
