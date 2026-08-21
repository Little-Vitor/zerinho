import { Box, Typography } from "@mui/material";
import { landingTokens as t } from "../tokens";

const ITEMS = [
  {
    title: "Planilha de fim de viagem",
    text: 'Guardanapo, calculadora do celular e "deixa eu somar de novo" na hora de ir embora.',
  },
  {
    title: '"Te pago semana que vem"',
    text: "Ninguém lembra o valor certo depois de um tempo — e vira desculpa pra nunca fechar.",
  },
  {
    title: "Quem pagou o quê?",
    text: "Sem registro, ninguém sabe quem já pagou, quem falta, e quanto cada um deve pra quem.",
  },
];

export function ProblemSection() {
  return (
    <Box component="section" sx={{ py: "68px" }}>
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
          <Typography component="h2" sx={{ fontFamily: t.fontDisplay, fontWeight: 700, fontSize: "clamp(1.6rem, 2.6vw, 2.05rem)", textWrap: "balance", m: 0, color: t.ink }}>
            Todo grupo já viveu isso.
          </Typography>
          <Typography sx={{ mt: "14px", color: t.muted, fontSize: "1.02rem", maxWidth: "48ch" }}>
            O Zerinho existe pra riscar essas três coisas da próxima viagem.
          </Typography>
        </Box>

        <Box component="dl" sx={{ display: "flex", flexDirection: "column", m: 0 }}>
          {ITEMS.map((item, i) => (
            <Box
              key={item.title}
              sx={{
                py: "18px",
                pt: i === 0 ? 0 : "18px",
                pb: i === ITEMS.length - 1 ? 0 : "18px",
                borderBottom: i === ITEMS.length - 1 ? "none" : `1px dashed ${t.lineStrong}`,
              }}
            >
              <Typography
                component="dt"
                sx={{
                  fontWeight: 700,
                  fontSize: "1rem",
                  m: "0 0 4px",
                  display: "inline-block",
                  color: t.ink,
                  textDecorationLine: "line-through",
                  textDecorationColor: t.primary,
                  textDecorationThickness: "1.5px",
                }}
              >
                {item.title}
              </Typography>
              <Typography component="dd" sx={{ m: 0, color: t.muted, fontSize: "0.92rem", maxWidth: "52ch" }}>
                {item.text}
              </Typography>
            </Box>
          ))}
        </Box>
      </Box>
    </Box>
  );
}
