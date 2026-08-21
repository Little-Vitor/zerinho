import { useState } from "react";
import { isAxiosError } from "axios";
import { Alert, Button, Link, Stack, TextField } from "@mui/material";
import { Link as RouterLink, useNavigate, useSearchParams } from "react-router-dom";
import { AuthLayout } from "../components/AuthLayout";
import { PasswordField } from "../components/PasswordField";
import { useLoginMutation } from "../hooks/useAuthMutations";
import { useAuth } from "../hooks/AuthContext";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";

export function LoginPage() {
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const { setSession } = useAuth();
  const loginMutation = useLoginMutation();
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const redirectTo = searchParams.get("redirect") || "/";
  const isPendingApproval = isAxiosError(loginMutation.error) && loginMutation.error.response?.status === 403;

  const handleSubmit = (event: { preventDefault: () => void }) => {
    event.preventDefault();
    loginMutation.mutate(
      { email, password },
      {
        onSuccess: (result) => {
          setSession(result);
          navigate(redirectTo);
        },
      },
    );
  };

  return (
    <AuthLayout title="Entrar" subtitle="Acesse seus eventos e despesas compartilhadas">
      <Stack component="form" spacing={2} onSubmit={handleSubmit}>
        {loginMutation.isError && (
          <Alert severity={isPendingApproval ? "warning" : "error"}>
            {getErrorMessage(loginMutation.error)}
          </Alert>
        )}
        <TextField
          label="E-mail"
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          fullWidth
          autoFocus
          error={loginMutation.isError}
        />
        <PasswordField
          label="Senha"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          fullWidth
          error={loginMutation.isError}
        />
        <Button type="button" variant="contained" size="large" disabled={loginMutation.isPending} onClick={handleSubmit}>
          {loginMutation.isPending ? "Entrando..." : "Entrar"}
        </Button>
        <Stack direction="row" sx={{ justifyContent: "space-between" }}>
          <Link component={RouterLink} to="/forgot-password" variant="body2">
            Esqueci minha senha
          </Link>
          <Link
            component={RouterLink}
            to={`/register${searchParams.get("redirect") ? `?redirect=${encodeURIComponent(redirectTo)}` : ""}`}
            variant="body2"
          >
            Criar conta
          </Link>
        </Stack>
      </Stack>
    </AuthLayout>
  );
}
