import { useState } from "react";
import { Alert, Button, Link, Stack, TextField } from "@mui/material";
import { Link as RouterLink } from "react-router-dom";
import { AuthLayout } from "../components/AuthLayout";
import { useForgotPasswordMutation } from "../hooks/useAuthMutations";

export function ForgotPasswordPage() {
  const forgotPasswordMutation = useForgotPasswordMutation();
  const [email, setEmail] = useState("");

  const handleSubmit = (event: { preventDefault: () => void }) => {
    event.preventDefault();
    forgotPasswordMutation.mutate(email);
  };

  return (
    <AuthLayout title="Recuperar senha" subtitle="Enviaremos um link de redefinição para o seu e-mail">
      {forgotPasswordMutation.isSuccess ? (
        <Stack spacing={2}>
          <Alert severity="success">
            Se o e-mail informado estiver cadastrado, você receberá um link para redefinir sua senha.
          </Alert>
          <Link component={RouterLink} to="/login" variant="body2" sx={{ alignSelf: "center" }}>
            Voltar ao login
          </Link>
        </Stack>
      ) : (
        <Stack component="form" spacing={2} onSubmit={handleSubmit}>
          <TextField
            label="E-mail"
            type="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            required
            fullWidth
            autoFocus
          />
          <Button type="button" variant="contained" size="large" disabled={forgotPasswordMutation.isPending} onClick={handleSubmit}>
            {forgotPasswordMutation.isPending ? "Enviando..." : "Enviar link"}
          </Button>
          <Link component={RouterLink} to="/login" variant="body2" sx={{ alignSelf: "center" }}>
            Voltar ao login
          </Link>
        </Stack>
      )}
    </AuthLayout>
  );
}
