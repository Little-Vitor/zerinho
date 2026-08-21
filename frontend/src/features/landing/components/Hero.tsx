import { useRef } from "react";
import { Box, Button, Typography } from "@mui/material";
import { useBaselineRuleGrid } from "../../../shared/hooks/useBaselineRuleGrid";
import { landingTokens as t } from "../tokens";

export function Hero() {
  const heroRef = useRef<HTMLElement>(null);
  const h1Ref = useRef<HTMLHeadingElement>(null);
  const ledeRef = useRef<HTMLParagraphElement>(null);
  const actionsRowRef = useRef<HTMLDivElement>(null);
  const actionsRefRef = useRef<HTMLAnchorElement>(null);

  useBaselineRuleGrid(heroRef, h1Ref, [
    { marginRef: ledeRef, measureRef: ledeRef },
    { marginRef: actionsRowRef, measureRef: actionsRefRef },
  ]);

  return (
    <Box
      component="section"
      ref={heroRef}
      sx={{
        "--rule-h": "14px",
        "--rule-offset": "14px",
        bgcolor: t.bg,
        color: t.ink,
        pt: "calc(var(--rule-h) * 3)",
        pb: "calc(var(--rule-h) * 5)",
        backgroundImage: `repeating-linear-gradient(to bottom, transparent 0, transparent calc(var(--rule-h) - 1px), ${t.line} calc(var(--rule-h) - 1px), ${t.line} var(--rule-h))`,
        backgroundPosition: "0 calc(var(--rule-offset) - var(--rule-h))",
      }}
    >
      <Box sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
        <Box
          sx={{
            display: "grid",
            gridTemplateColumns: { xs: "1fr", md: "1.1fr 0.9fr" },
            gap: 7,
            alignItems: "center",
            pt: "28px",
          }}
        >
          <Box>
            <Typography
              component="span"
              sx={{
                display: "block",
                fontFamily: t.fontMono,
                fontSize: "0.72rem",
                fontWeight: 500,
                letterSpacing: "0.1em",
                textTransform: "uppercase",
                color: t.mutedDark,
                mb: "20px",
              }}
            >
              Divisão de despesas em grupo
            </Typography>

            <Typography
              ref={h1Ref}
              component="h1"
              sx={{
                fontFamily: t.fontDisplay,
                fontWeight: 700,
                fontSize: "clamp(2.3rem, 4.6vw, 3.4rem)",
                lineHeight: 1.15,
                textTransform: "uppercase",
                letterSpacing: "0.01em",
                textWrap: "balance",
                m: 0,
              }}
            >
              A conta sempre
              <br />
              fecha <Box component="em" sx={{ fontStyle: "normal", color: t.primary }}>no zerinho</Box>.
            </Typography>

            <Typography
              ref={ledeRef}
              component="p"
              sx={{
                mt: "18px",
                mb: 0,
                fontSize: "1.08rem",
                maxWidth: "42ch",
                color: t.muted,
              }}
            >
              Crie o evento, lance as despesas, convide a galera. O Zerinho calcula quem paga quem
              — sem planilha, sem &quot;depois eu te devolvo&quot;.
            </Typography>

            <Box
              ref={actionsRowRef}
              sx={{
                display: "flex",
                alignItems: "center",
                flexWrap: "wrap",
                gap: "22px",
                mt: "28px",
                mb: "22px",
              }}
            >
              <Button
                href="#como-funciona"
                variant="contained"
                sx={{
                  bgcolor: t.brand,
                  color: "#FFFFFF",
                  fontWeight: 700,
                  borderRadius: "8px",
                  px: "20px",
                  py: "12px",
                  boxShadow: `0 3px 8px -3px ${t.shadow}`,
                  textTransform: "none",
                  "&:hover": { bgcolor: t.brandDark },
                }}
              >
                Ver como funciona
              </Button>
              <Box
                ref={actionsRefRef}
                component="a"
                href="#recursos"
                sx={{
                  fontWeight: 700,
                  fontSize: "0.94rem",
                  color: t.primary,
                  textDecoration: "none",
                  borderBottom: "1.5px solid transparent",
                  "&:hover": { borderBottomColor: t.primary },
                }}
              >
                Conhecer os recursos →
              </Box>
            </Box>

            <Typography sx={{ m: 0, fontSize: "0.85rem", color: t.mutedDark }}>
              Para viagens, repúblicas e qualquer evento em grupo. Funciona instalado como app no
              celular.
            </Typography>
          </Box>

          <ReceiptMock />
        </Box>
      </Box>
    </Box>
  );
}

function ReceiptMock() {
  const rows: [string, string][] = [
    ["Pousada", "R$ 480,00"],
    ["Mercado", "R$ 132,50"],
    ["Gasolina", "R$ 210,00"],
    ["Churrasco", "R$ 168,90"],
  ];

  return (
    <Box sx={{ maxWidth: 320, mx: "auto", position: "relative", filter: `drop-shadow(0 18px 28px ${t.shadow})` }}>
      <Box
        sx={{
          position: "absolute",
          top: -12,
          right: -14,
          zIndex: 2,
          bgcolor: t.stampBg,
          color: t.stampInk,
          border: `1.5px dashed ${t.stampBorder}`,
          borderRadius: "8px",
          fontFamily: t.fontMono,
          fontWeight: 500,
          fontSize: "0.68rem",
          letterSpacing: "0.08em",
          px: "10px",
          py: "6px",
          transform: "rotate(6deg)",
        }}
      >
        ACERTADO ✓
      </Box>

      <Box
        sx={{
          position: "relative",
          bgcolor: t.surface,
          color: t.surfaceInk,
          borderRadius: "12px 12px 0 0",
          px: "24px",
          pt: "26px",
          pb: "18px",
          "&::after": {
            content: '""',
            position: "absolute",
            left: 0,
            right: 0,
            bottom: -13,
            height: 13,
            backgroundImage: `linear-gradient(135deg, ${t.surface} 50%, transparent 51%), linear-gradient(45deg, ${t.surface} 50%, transparent 51%)`,
            backgroundSize: "18px 13px",
            backgroundPosition: "0 0, 9px 0",
            backgroundRepeat: "repeat-x",
          },
        }}
      >
        <Box sx={{ textAlign: "center", pb: "14px", mb: "12px", borderBottom: `1.5px dashed ${t.surfaceLineStrong}` }}>
          <Typography sx={{ fontFamily: t.fontDisplay, fontWeight: 700, fontSize: "1.2rem" }}>
            Praia em Maresias
          </Typography>
          <Typography
            sx={{ fontFamily: t.fontMono, fontSize: "0.68rem", color: t.surfaceMuted, letterSpacing: "0.04em", mt: "3px" }}
          >
            6 PARTICIPANTES · 3 DIAS
          </Typography>
        </Box>

        {rows.map(([label, value]) => (
          <Box key={label} sx={{ display: "flex", justifyContent: "space-between", gap: "12px", fontSize: "0.87rem", py: "5px" }}>
            <span>{label}</span>
            <Box component="span" sx={{ fontFamily: t.fontMono, fontVariantNumeric: "tabular-nums", color: t.surfaceMuted }}>
              {value}
            </Box>
          </Box>
        ))}

        <Box
          sx={{
            display: "flex",
            justifyContent: "space-between",
            alignItems: "baseline",
            mt: "10px",
            pt: "12px",
            borderTop: `1.5px dashed ${t.surfaceLineStrong}`,
          }}
        >
          <Typography sx={{ fontFamily: t.fontMono, fontSize: "0.7rem", letterSpacing: "0.06em", textTransform: "uppercase", color: t.surfaceMuted }}>
            Saldo final
          </Typography>
          <Typography sx={{ fontFamily: t.fontMono, fontVariantNumeric: "tabular-nums", fontWeight: 600, fontSize: "1.3rem", color: t.brand }}>
            R$ 0,00
          </Typography>
        </Box>
      </Box>
    </Box>
  );
}
