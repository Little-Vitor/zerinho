import { Box, Typography } from "@mui/material";
import { landingTokens as t } from "../tokens";

const QUICK_ACTIONS = [
  {
    title: "Nova despesa",
    desc: "Lançar um gasto",
    icon: <path d="M6 3h12v18l-3-2-3 2-3-2-3 2V3z" />,
  },
  {
    title: "Ver acerto",
    desc: "Quem deve pra quem",
    icon: <path d="M4 8h11M11 5l4 3-4 3M20 16H9M13 13l-4 3 4 3" />,
  },
  {
    title: "Convidar",
    desc: "Link ou QR Code",
    icon: (
      <>
        <circle cx="8.5" cy="7" r="3.2" />
        <path d="M2 20c0-3.3 2.9-6 6.5-6" />
        <path d="M15 8h6M18 5v6" />
      </>
    ),
  },
  {
    title: "Painel",
    desc: "Gastos por categoria",
    icon: (
      <>
        <circle cx="12" cy="12" r="9" />
        <path d="M12 3v9l7 4" />
      </>
    ),
  },
];

const BARS = [
  { height: 45, accent: false },
  { height: 78, accent: true },
  { height: 32, accent: false },
  { height: 60, accent: true },
  { height: 24, accent: false },
];

const BALANCE_ROWS = [
  { initials: "JM", name: "João", amount: "+ R$ 142,30", positive: true },
  { initials: "CS", name: "Camila", amount: "+ R$ 68,00", positive: true },
  { initials: "PL", name: "Pedro", amount: "− R$ 96,80", positive: false },
  { initials: "RT", name: "Rafa", amount: "− R$ 113,50", positive: false },
];

export function PanelSection() {
  return (
    <Box component="section" id="painel" sx={{ py: "68px" }}>
      <Box
        sx={{
          maxWidth: 1080,
          mx: "auto",
          px: 3,
          display: "grid",
          gridTemplateColumns: { xs: "1fr", md: "0.85fr 1.3fr" },
          gap: { xs: "28px", md: "48px" },
        }}
      >
        <Box>
          <Typography
            component="span"
            sx={{ display: "block", fontFamily: t.fontMono, fontSize: "0.72rem", fontWeight: 500, letterSpacing: "0.1em", textTransform: "uppercase", color: t.mutedDark, mb: "12px" }}
          >
            Na prática
          </Typography>
          <Typography component="h2" sx={{ fontFamily: t.fontDisplay, fontWeight: 700, fontSize: "clamp(1.6rem, 2.6vw, 2.05rem)", textWrap: "balance", m: 0, color: t.ink }}>
            O painel de cada evento, sempre à mão.
          </Typography>
          <Typography sx={{ mt: "14px", color: t.muted, fontSize: "1.02rem", maxWidth: "48ch" }}>
            Ações rápidas para lançar despesas e convidar participantes. Abaixo, o resumo de quem
            está devendo — o mesmo painel que abre junto com o evento.
          </Typography>
        </Box>

        <Box sx={{ bgcolor: t.surface, color: t.surfaceInk, border: `1px solid ${t.surfaceLine}`, borderRadius: "12px", p: "24px" }}>
          <Box>
            <Typography sx={{ fontFamily: t.fontMono, fontSize: "0.68rem", letterSpacing: "0.06em", textTransform: "uppercase", color: t.surfaceMuted, mb: "14px" }}>
              Praia em Maresias · ações rápidas
            </Typography>

            <Box sx={{ display: "grid", gridTemplateColumns: { xs: "1fr 1fr", sm: "repeat(4, 1fr)" }, gap: "14px" }}>
              {QUICK_ACTIONS.map((action) => (
                <Box key={action.title} sx={{ display: "flex", flexDirection: "column", gap: "8px" }}>
                  <Box sx={{ width: 26, height: 26, borderRadius: "6px", bgcolor: t.surfacePrimaryTint, color: t.surfacePrimary, display: "grid", placeItems: "center" }}>
                    <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round">
                      {action.icon}
                    </svg>
                  </Box>
                  <Typography sx={{ fontWeight: 700, fontSize: "0.82rem", color: t.surfaceInk }}>{action.title}</Typography>
                  <Typography sx={{ fontSize: "0.72rem", color: t.surfaceMuted }}>{action.desc}</Typography>
                </Box>
              ))}
            </Box>

            <Box sx={{ display: "flex", alignItems: "flex-end", gap: "8px", height: 64, mt: "18px" }}>
              {BARS.map((bar, i) => (
                <Box
                  key={i}
                  sx={{
                    flex: 1,
                    borderRadius: "3px 3px 0 0",
                    opacity: 0.85,
                    bgcolor: bar.accent ? t.brand : t.surfacePrimary,
                    height: `${bar.height}%`,
                  }}
                />
              ))}
            </Box>
          </Box>

          <Box sx={{ borderTop: `1px dashed ${t.surfaceLineStrong}`, mt: "20px", pt: "20px" }}>
            <Typography sx={{ fontFamily: t.fontMono, fontSize: "0.68rem", letterSpacing: "0.06em", textTransform: "uppercase", color: t.surfaceMuted, mb: "14px" }}>
              Resumo do acerto
            </Typography>

            {BALANCE_ROWS.map((row, i) => (
              <Box
                key={row.initials}
                sx={{
                  display: "flex",
                  justifyContent: "space-between",
                  alignItems: "center",
                  py: "9px",
                  pt: i === 0 ? 0 : "9px",
                  pb: i === BALANCE_ROWS.length - 1 ? 0 : "9px",
                  borderBottom: i === BALANCE_ROWS.length - 1 ? "none" : `1px dashed ${t.surfaceLineStrong}`,
                }}
              >
                <Box sx={{ display: "flex", alignItems: "center", gap: "10px", fontWeight: 700, fontSize: "0.88rem", color: t.surfaceInk }}>
                  <Box
                    sx={{
                      width: 24,
                      height: 24,
                      borderRadius: "50%",
                      bgcolor: t.surfacePrimaryTint,
                      color: t.surfacePrimary,
                      display: "grid",
                      placeItems: "center",
                      fontFamily: t.fontMono,
                      fontSize: "0.64rem",
                      fontWeight: 600,
                      flex: "none",
                    }}
                  >
                    {row.initials}
                  </Box>
                  {row.name}
                </Box>
                <Box
                  component="span"
                  sx={{
                    fontFamily: t.fontMono,
                    fontVariantNumeric: "tabular-nums",
                    fontWeight: 600,
                    fontSize: "0.88rem",
                    color: row.positive ? t.surfacePrimary : t.surfaceInk,
                  }}
                >
                  {row.amount}
                </Box>
              </Box>
            ))}
          </Box>
        </Box>
      </Box>
    </Box>
  );
}
