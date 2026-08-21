import { Box } from "@mui/material";
import { landingTokens as t } from "../tokens";

export function Footer() {
  return (
    <Box component="footer" sx={{ py: "40px 0 56px" }}>
      <Box sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
        <Box sx={{ borderTop: `1.5px dashed ${t.lineStrong}`, mb: "28px" }} />
        <Box
          sx={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "center",
            flexWrap: "wrap",
            gap: "14px",
            color: t.mutedDark,
            fontSize: "0.83rem",
          }}
        >
          <Box sx={{ display: "flex", alignItems: "center", gap: "9px", fontWeight: 600, color: t.muted }}>
            <Box
              sx={{
                width: 22,
                height: 22,
                borderRadius: "7px",
                bgcolor: t.brand,
                color: "#fff",
                display: "grid",
                placeItems: "center",
                fontFamily: t.fontMono,
                fontWeight: 500,
                fontSize: "0.58rem",
                flex: "none",
              }}
            >
              R$0
            </Box>
            Zerinho
          </Box>
          <Box>Organize e divida despesas de qualquer evento com seus amigos.</Box>
        </Box>
      </Box>
    </Box>
  );
}
