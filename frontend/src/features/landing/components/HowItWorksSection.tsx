import { Box, Typography } from "@mui/material";
import { landingTokens as t } from "../tokens";

const STEPS = [
  { num: "01", title: "Crie o evento", text: "Viagem, churrasco, república — qualquer rolê em grupo entra no Zerinho." },
  { num: "02", title: "Convide a galera", text: "Link ou QR Code: quem escaneia, entra direto no grupo." },
  { num: "03", title: "Lance as despesas", text: "Foto do comprovante, categoria e quem participou daquele gasto." },
  { num: "04", title: "Veja o acerto", text: "O Zerinho calcula quem deve pra quem, no menor número de transferências." },
];

export function HowItWorksSection() {
  return (
    <Box component="section" id="como-funciona" sx={{ py: "68px" }}>
      <Box sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
        <Box sx={{ maxWidth: 620, mb: "36px" }}>
          <Typography
            component="span"
            sx={{ display: "block", fontFamily: t.fontMono, fontSize: "0.72rem", fontWeight: 500, letterSpacing: "0.1em", textTransform: "uppercase", color: t.mutedDark, mb: "12px" }}
          >
            Como funciona
          </Typography>
          <Typography component="h2" sx={{ fontFamily: t.fontDisplay, fontWeight: 700, fontSize: "clamp(1.6rem, 2.6vw, 2.05rem)", textWrap: "balance", m: 0, color: t.ink }}>
            Do convite ao acerto, em quatro passos.
          </Typography>
        </Box>

        <Box component="ol" sx={{ listStyle: "none", m: 0, p: 0 }}>
          {STEPS.map((step, i) => (
            <Box
              key={step.num}
              component="li"
              sx={{
                display: "grid",
                gridTemplateColumns: { xs: "34px 1fr", sm: "56px 1fr" },
                gap: { xs: "14px", sm: "20px" },
                py: "22px",
                pt: i === 0 ? 0 : "22px",
                pb: i === STEPS.length - 1 ? 0 : "22px",
                borderBottom: i === STEPS.length - 1 ? "none" : `1px dashed ${t.lineStrong}`,
              }}
            >
              <Typography sx={{ fontFamily: t.fontMono, color: t.mutedDark, fontSize: "0.95rem", pt: "2px" }}>{step.num}</Typography>
              <Box>
                <Typography component="h3" sx={{ fontFamily: t.fontBody, fontSize: "1.02rem", fontWeight: 800, m: "0 0 5px", color: t.ink }}>
                  {step.title}
                </Typography>
                <Typography sx={{ m: 0, color: t.muted, fontSize: "0.92rem", maxWidth: "56ch" }}>{step.text}</Typography>
              </Box>
            </Box>
          ))}
        </Box>
      </Box>
    </Box>
  );
}
