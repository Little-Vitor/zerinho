import { Box, Button, Typography } from "@mui/material";
import { Link as RouterLink } from "react-router-dom";
import { landingTokens as t } from "../tokens";

export function ClosingSection() {
  return (
    <Box component="section" sx={{ py: "68px" }}>
      <Box sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
        <Box sx={{ maxWidth: "46ch" }}>
          <Typography component="h2" sx={{ fontFamily: t.fontDisplay, fontWeight: 700, fontSize: "clamp(1.6rem, 2.6vw, 2.1rem)", textWrap: "balance", m: 0, mb: "12px", color: t.ink }}>
            Pronto pra fechar essa conta no zerinho?
          </Typography>
          <Typography sx={{ mb: "24px", color: t.muted, fontSize: "1.02rem" }}>
            Crie o primeiro evento, convide o grupo e deixe as contas com o Zerinho.
          </Typography>
          <Button
            component={RouterLink}
            to="/login"
            variant="contained"
            sx={{
              bgcolor: t.brand,
              color: "#FFFFFF",
              fontWeight: 700,
              borderRadius: "8px",
              px: "20px",
              py: "12px",
              textTransform: "none",
              boxShadow: `0 3px 8px -3px ${t.shadow}`,
              "&:hover": { bgcolor: t.brandDark },
            }}
          >
            Começar agora
          </Button>
        </Box>
      </Box>
    </Box>
  );
}
