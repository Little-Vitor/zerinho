import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import {
  Alert,
  AppBar,
  Avatar,
  Box,
  Button,
  CircularProgress,
  Container,
  FormControl,
  IconButton,
  InputLabel,
  MenuItem,
  Paper,
  Select,
  Stack,
  TextField,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import WarningAmberIcon from "@mui/icons-material/WarningAmber";
import PhotoCameraIcon from "@mui/icons-material/PhotoCamera";
import { useMyProfile, useUpdateMyProfile, useUploadMyAvatar } from "../hooks/useMyProfile";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { validatePixKeyFormat } from "../../../shared/utils/pixKeyValidation";
import { COUNTRIES } from "../../../shared/constants/countries";
import { BRAZILIAN_DDDS } from "../../../shared/constants/brazilianDdd";

type PixKeyKind = "cpf" | "cnpj" | "email" | "phone" | "random";

const KIND_LABELS: Record<PixKeyKind, string> = {
  cpf: "CPF",
  cnpj: "CNPJ",
  email: "E-mail",
  phone: "Telefone",
  random: "Chave aleatória",
};

const KIND_PLACEHOLDERS: Record<Exclude<PixKeyKind, "phone">, string> = {
  cpf: "000.000.000-00",
  cnpj: "00.000.000/0000-00",
  email: "seuemail@exemplo.com",
  random: "123e4567-e89b-12d3-a456-426614174000",
};

/** Tenta decompor uma chave Pix de telefone existente em país + DDD + número. */
function parseExistingPhone(rawKey: string): { dialCode: string; ddd: string; number: string } {
  const digits = rawKey.replace(/\D/g, "");

  if (rawKey.startsWith("+55")) {
    return { dialCode: "55", ddd: digits.slice(2, 4), number: digits.slice(4) };
  }

  const sortedByLength = [...COUNTRIES].sort((a, b) => b.dialCode.length - a.dialCode.length);
  const matched = sortedByLength.find((c) => digits.startsWith(c.dialCode));
  if (matched) {
    return { dialCode: matched.dialCode, ddd: "", number: digits.slice(matched.dialCode.length) };
  }
  return { dialCode: "55", ddd: "", number: digits };
}

export function ProfilePage() {
  const navigate = useNavigate();
  const { data: profile, isLoading } = useMyProfile();
  const updateProfile = useUpdateMyProfile();
  const uploadAvatar = useUploadMyAvatar();
  const avatarInputRef = useRef<HTMLInputElement>(null);
  const [name, setName] = useState("");
  const [pixKind, setPixKind] = useState<PixKeyKind>("email");
  const [pixValue, setPixValue] = useState("");
  const [dialCode, setDialCode] = useState("55");
  const [ddd, setDdd] = useState("");
  const [phoneNumber, setPhoneNumber] = useState("");
  const [pixTouched, setPixTouched] = useState(false);
  const [hadPixOnLoad, setHadPixOnLoad] = useState(false);

  useEffect(() => {
    if (!profile) return;
    setName(profile.name);
    setHadPixOnLoad(!!profile.pixKey);

    if (!profile.pixKey) return;

    const detected = validatePixKeyFormat(profile.pixKey).type;
    if (detected === "phone") {
      setPixKind("phone");
      const parsed = parseExistingPhone(profile.pixKey);
      setDialCode(parsed.dialCode);
      setDdd(parsed.ddd);
      setPhoneNumber(parsed.number);
    } else if (detected) {
      setPixKind(detected);
      setPixValue(profile.pixKey);
    }
  }, [profile]);

  const composedPixKey =
    pixKind === "phone"
      ? phoneNumber.trim()
        ? `+${dialCode}${ddd}${phoneNumber.replace(/\D/g, "")}`
        : ""
      : pixValue.trim();

  const pixIsEmpty = composedPixKey === "";
  const pixValidation = pixIsEmpty ? null : validatePixKeyFormat(composedPixKey);
  const pixHasFormatError = pixTouched && pixValidation !== null && !pixValidation.valid;
  const highlightMissingPix = pixIsEmpty && hadPixOnLoad === false;

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    setPixTouched(true);
    if (!pixIsEmpty && !validatePixKeyFormat(composedPixKey).valid) {
      return;
    }
    updateProfile.mutate({ name, avatarUrl: profile?.avatarUrl, pixKey: composedPixKey || null });
  };

  const handleAvatarChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;
    uploadAvatar.mutate(file);
    event.target.value = "";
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
            {uploadAvatar.isError && <Alert severity="error">{getErrorMessage(uploadAvatar.error)}</Alert>}

            <Stack sx={{ alignItems: "center" }}>
              <Box sx={{ position: "relative", width: 96, height: 96 }}>
                <Avatar src={profile?.avatarUrl ?? undefined} sx={{ width: 96, height: 96, fontSize: 36 }}>
                  {name ? name[0]?.toUpperCase() : profile?.email?.[0]?.toUpperCase()}
                </Avatar>
                <IconButton
                  size="small"
                  onClick={() => avatarInputRef.current?.click()}
                  disabled={uploadAvatar.isPending}
                  sx={{
                    position: "absolute",
                    bottom: -4,
                    right: -4,
                    bgcolor: "primary.main",
                    color: "primary.contrastText",
                    "&:hover": { bgcolor: "primary.dark" },
                  }}
                >
                  {uploadAvatar.isPending ? <CircularProgress size={16} color="inherit" /> : <PhotoCameraIcon fontSize="small" />}
                </IconButton>
                <input
                  ref={avatarInputRef}
                  type="file"
                  accept="image/jpeg,image/png,image/webp"
                  hidden
                  onChange={handleAvatarChange}
                />
              </Box>
            </Stack>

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

                <FormControl fullWidth>
                  <InputLabel id="pix-kind-label">Tipo de chave Pix</InputLabel>
                  <Select
                    labelId="pix-kind-label"
                    label="Tipo de chave Pix"
                    value={pixKind}
                    onChange={(e) => {
                      setPixKind(e.target.value as PixKeyKind);
                      setPixValue("");
                      setPhoneNumber("");
                      setPixTouched(false);
                    }}
                  >
                    {Object.entries(KIND_LABELS).map(([value, label]) => (
                      <MenuItem key={value} value={value}>
                        {label}
                      </MenuItem>
                    ))}
                  </Select>
                </FormControl>

                {pixKind === "phone" ? (
                  <Stack direction={{ xs: "column", sm: "row" }} spacing={1.5}>
                    <FormControl sx={{ minWidth: { sm: 160 } }}>
                      <InputLabel id="pix-country-label">País</InputLabel>
                      <Select
                        labelId="pix-country-label"
                        label="País"
                        value={dialCode}
                        onChange={(e) => {
                          setDialCode(e.target.value);
                          setDdd("");
                        }}
                      >
                        {COUNTRIES.map((country) => (
                          <MenuItem key={country.code} value={country.dialCode}>
                            {country.name} (+{country.dialCode})
                          </MenuItem>
                        ))}
                      </Select>
                    </FormControl>

                    {dialCode === "55" && (
                      <FormControl sx={{ minWidth: { sm: 130 } }}>
                        <InputLabel id="pix-ddd-label">DDD</InputLabel>
                        <Select
                          labelId="pix-ddd-label"
                          label="DDD"
                          value={ddd}
                          onChange={(e) => setDdd(e.target.value)}
                        >
                          {BRAZILIAN_DDDS.map((item) => (
                            <MenuItem key={item.ddd} value={item.ddd}>
                              {item.ddd} — {item.state}
                            </MenuItem>
                          ))}
                        </Select>
                      </FormControl>
                    )}

                    <TextField
                      label="Número"
                      value={phoneNumber}
                      onChange={(e) => setPhoneNumber(e.target.value)}
                      onBlur={() => setPixTouched(true)}
                      fullWidth
                      placeholder="987654321"
                      error={pixHasFormatError}
                    />
                  </Stack>
                ) : (
                  <TextField
                    label={KIND_LABELS[pixKind]}
                    value={pixValue}
                    onChange={(e) => setPixValue(e.target.value)}
                    onBlur={() => setPixTouched(true)}
                    fullWidth
                    placeholder={KIND_PLACEHOLDERS[pixKind]}
                    error={pixHasFormatError}
                  />
                )}

                <Typography variant="caption" color={pixHasFormatError ? "error" : "text.secondary"}>
                  {pixHasFormatError
                    ? "Essa chave não parece válida — confira o CPF/CNPJ ou o formato digitado."
                    : "Usada para gerar o QR Code de pagamento quando alguém te deve dinheiro em um evento."}
                </Typography>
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
