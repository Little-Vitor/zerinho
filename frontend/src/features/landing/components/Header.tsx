import { Box } from "@mui/material";
import { landingTokens as t } from "../tokens";

const NAV_LINKS = [
  { href: "#como-funciona", label: "Como funciona" },
  { href: "#recursos", label: "Recursos" },
  { href: "#painel", label: "Painel" },
];

export function Header() {
  return (
    <Box component="header" sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
      <Box
        component="nav"
        sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", py: "24px" }}
      >
        <Box
          sx={{
            display: "flex",
            alignItems: "center",
            gap: "9px",
            fontFamily: t.fontDisplay,
            fontWeight: 700,
            fontSize: "1.3rem",
            color: t.ink,
          }}
        >
          <Box
            sx={{
              width: 28,
              height: 28,
              borderRadius: "7px",
              bgcolor: t.brand,
              color: "#fff",
              display: "grid",
              placeItems: "center",
              fontFamily: t.fontMono,
              fontWeight: 500,
              fontSize: "0.68rem",
              flex: "none",
            }}
          >
            R$0
          </Box>
          Zerinho
        </Box>

        <Box
          sx={{
            display: { xs: "none", sm: "flex" },
            gap: "30px",
            fontSize: "0.9rem",
            fontWeight: 600,
            color: t.muted,
          }}
        >
          {NAV_LINKS.map((link) => (
            <Box
              key={link.href}
              component="a"
              href={link.href}
              sx={{ textDecoration: "none", color: "inherit", transition: "color 0.15s ease", "&:hover": { color: t.ink } }}
            >
              {link.label}
            </Box>
          ))}
        </Box>
      </Box>
    </Box>
  );
}
