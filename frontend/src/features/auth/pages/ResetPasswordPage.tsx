import { useState } from "react";
import { Alert, Button, Link, Stack } from "@mui/material";
import { Link as RouterLink, useSearchParams } from "react-router-dom";
import { AuthLayout } from "../components/AuthLayout";
import { PasswordField } from "../components/PasswordField";
import { useResetPasswordMutation } from "../hooks/useAuthMutations";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";

export function ResetPasswordPage() {
  const [searchParams] = useSearchParams();
  const token = searchParams.get("token") ?? "";
  const resetPasswordMutation = useResetPasswordMutation();
  const [newPassword, setNewPassword] = useState("");

  const handleSubmit = (event: { preventDefault: () => void }) => {
    event.preventDefault();
    resetPasswordMutation.mutate({ token, newPassword });
  };

  if (!token) {
    return (
      <AuthLayout title="Link inválido">
        <Alert severity="error">O link de recuperação é inválido ou está incompleto.</Alert>
        <Link component={RouterLink} to="/forgot-password" variant="body2" sx={{ alignSelf: "center" }}>
          Solicitar novo link
        </Link>
      </AuthLayout>
    );
  }

  return (
    <AuthLayout title="Definir nova senha">
      {resetPasswordMutation.isSuccess ? (
        <Stack spacing={2}>
          <Alert severity="success">Senha redefinida com sucesso.</Alert>
          <Link component={RouterLink} to="/login" variant="body2" sx={{ alignSelf: "center" }}>
            Ir para o login
          </Link>
        </Stack>
      ) : (
        <Stack component="form" spacing={2} onSubmit={handleSubmit}>
          {resetPasswordMutation.isError && (
            <Alert severity="error">{getErrorMessage(resetPasswordMutation.error)}</Alert>
          )}
          <PasswordField
            label="Nova senha"
            value={newPassword}
            onChange={(e) => setNewPassword(e.target.value)}
            required
            fullWidth
            autoFocus
            helperText="Mínimo 8 caracteres, com letra maiúscula, minúscula e número."
          />
          <Button type="button" variant="contained" size="large" disabled={resetPasswordMutation.isPending} onClick={handleSubmit}>
            {resetPasswordMutation.isPending ? "Salvando..." : "Redefinir senha"}
          </Button>
        </Stack>
      )}
    </AuthLayout>
  );
}
