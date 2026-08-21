import { useMemo, useState } from "react";
import { Alert, Button, Link, Stack, TextField } from "@mui/material";
import { Link as RouterLink, useSearchParams } from "react-router-dom";
import { AuthLayout } from "../components/AuthLayout";
import { PasswordField } from "../components/PasswordField";
import { useRegisterMutation } from "../hooks/useAuthMutations";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { suggestEmailCorrection } from "../../../shared/utils/emailDomainSuggestion";

const PASSWORD_HELPER_TEXT = "Mínimo 8 caracteres, com letra maiúscula, minúscula e número.";

export function RegisterPage() {
  const [searchParams] = useSearchParams();
  const registerMutation = useRegisterMutation();
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [registered, setRegistered] = useState(false);

  const redirectTo = searchParams.get("redirect") || "/";
  const passwordsMismatch = confirmPassword.length > 0 && password !== confirmPassword;
  const emailSuggestion = useMemo(() => suggestEmailCorrection(email), [email]);

  const handleSubmit = (event: { preventDefault: () => void }) => {
    event.preventDefault();
    if (password !== confirmPassword) {
      return;
    }
    registerMutation.mutate(
      { name, email, password },
      {
        onSuccess: () => {
          setRegistered(true);
        },
      },
    );
  };

  if (registered) {
    return (
      <AuthLayout title="Criar conta" subtitle="Organize as despesas do seu próximo evento">
        <Stack spacing={2}>
          <Alert severity="success">
            Cadastro recebido! Aguarde a liberação do sistema, você será avisado por e-mail.
          </Alert>
          <Link
            component={RouterLink}
            to={`/login${searchParams.get("redirect") ? `?redirect=${encodeURIComponent(redirectTo)}` : ""}`}
            variant="body2"
            sx={{ alignSelf: "center" }}
          >
            Voltar para o login
          </Link>
        </Stack>
      </AuthLayout>
    );
  }

  return (
    <AuthLayout title="Criar conta" subtitle="Organize as despesas do seu próximo evento">
      <Stack component="form" spacing={2} onSubmit={handleSubmit}>
        {registerMutation.isError && (
          <Alert severity="error">{getErrorMessage(registerMutation.error)}</Alert>
        )}
        <TextField
          label="Nome"
          value={name}
          onChange={(e) => setName(e.target.value)}
          required
          fullWidth
          autoFocus
        />
        <TextField
          label="E-mail"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          fullWidth
        />
        {emailSuggestion && (
          <Alert
            severity="info"
            sx={{ py: 0 }}
            action={
              <Button color="inherit" size="small" onClick={() => setEmail(emailSuggestion)}>
                Usar
              </Button>
            }
          >
            Você quis dizer <strong>{emailSuggestion}</strong>?
          </Alert>
        )}
        <PasswordField
          label="Senha"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          fullWidth
          helperText={PASSWORD_HELPER_TEXT}
        />
        <PasswordField
          label="Confirmar senha"
          value={confirmPassword}
          onChange={(e) => setConfirmPassword(e.target.value)}
          required
          fullWidth
          error={passwordsMismatch}
          helperText={passwordsMismatch ? "As senhas não coincidem." : " "}
        />
        <Button
          type="button"
          variant="contained"
          size="large"
          disabled={registerMutation.isPending || passwordsMismatch}
          onClick={handleSubmit}
        >
          {registerMutation.isPending ? "Criando conta..." : "Criar conta"}
        </Button>
        <Link
          component={RouterLink}
          to={`/login${searchParams.get("redirect") ? `?redirect=${encodeURIComponent(redirectTo)}` : ""}`}
          variant="body2"
          sx={{ alignSelf: "center" }}
        >
          Já tenho uma conta
        </Link>
      </Stack>
    </AuthLayout>
  );
}
