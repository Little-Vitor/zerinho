import { Box, Typography } from "@mui/material";
import { landingTokens as t } from "../tokens";

const FEATURES = [
  { title: "Eventos e viagens", text: "Organize cada rolê separado: quem vai, quanto já foi gasto e o que falta." },
  { title: "Despesas com comprovante", text: "Anexe a foto do recibo, escolha a categoria e quem participou daquele gasto." },
  { title: "Rateio automático", text: "Divisão calculada na hora, igual ou por participante escolhido em cada despesa." },
  { title: "Acerto de contas", text: "Resumo final claro de quem deve pra quem, com o menor número de transferências." },
  { title: "Painel com gráficos", text: "Visualize gastos por categoria e por pessoa em gráficos simples de entender." },
  { title: "Convite por QR Code", text: "Cada evento tem seu código: escaneou, entrou no grupo, sem digitar nada." },
  { title: "Notificações", text: "Avisos automáticos de nova despesa lançada ou cobrança pendente no grupo." },
  { title: "Instale como app", text: "Adicione à tela inicial e use como um aplicativo nativo, direto do navegador." },
];

export function FeaturesSection() {
  return (
    <Box component="section" id="recursos" sx={{ py: "68px" }}>
      <Box sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
        <Box sx={{ maxWidth: 620, mb: "36px" }}>
          <Typography
            component="span"
            sx={{ display: "block", fontFamily: t.fontMono, fontSize: "0.72rem", fontWeight: 500, letterSpacing: "0.1em", textTransform: "uppercase", color: t.mutedDark, mb: "12px" }}
          >
            Recursos
          </Typography>
          <Typography component="h2" sx={{ fontFamily: t.fontDisplay, fontWeight: 700, fontSize: "clamp(1.6rem, 2.6vw, 2.05rem)", textWrap: "balance", m: 0, color: t.ink }}>
            Tudo que um grupo precisa pra fechar a conta.
          </Typography>
          <Typography sx={{ mt: "10px", color: t.muted, fontSize: "1.02rem", maxWidth: "48ch" }}>
            Da criação do evento ao relatório final, sem sair do app.
          </Typography>
        </Box>

        <Box
          component="dl"
          sx={{ display: "grid", gridTemplateColumns: { xs: "1fr", md: "1fr 1fr" }, columnGap: "48px", m: 0 }}
        >
          {FEATURES.map((feature, i) => (
            <Box
              key={feature.title}
              sx={{ py: "17px", pt: i < 2 ? 0 : "17px", borderBottom: `1px dashed ${t.lineStrong}` }}
            >
              <Typography component="dt" sx={{ fontWeight: 800, fontSize: "0.96rem", m: "0 0 4px", display: "block", color: t.ink }}>
                {feature.title}
              </Typography>
              <Typography component="dd" sx={{ m: 0, color: t.muted, fontSize: "0.9rem" }}>
                {feature.text}
              </Typography>
            </Box>
          ))}
        </Box>
      </Box>
    </Box>
  );
}
