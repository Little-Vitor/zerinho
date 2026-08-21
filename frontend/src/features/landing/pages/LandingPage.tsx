import { useEffect } from "react";
import { Box } from "@mui/material";
import { Header } from "../components/Header";
import { Hero } from "../components/Hero";
import { TearDivider } from "../components/TearDivider";
import { ProblemSection } from "../components/ProblemSection";
import { HowItWorksSection } from "../components/HowItWorksSection";
import { FeaturesSection } from "../components/FeaturesSection";
import { PanelSection } from "../components/PanelSection";
import { ClosingSection } from "../components/ClosingSection";
import { Footer } from "../components/Footer";
import { GOOGLE_FONTS_HREF, landingTokens as t } from "../tokens";

function useGoogleFonts(href: string) {
  useEffect(() => {
    const link = document.createElement("link");
    link.rel = "stylesheet";
    link.href = href;
    document.head.appendChild(link);
    return () => {
      document.head.removeChild(link);
    };
  }, [href]);
}

export function LandingPage() {
  useGoogleFonts(GOOGLE_FONTS_HREF);

  return (
    <Box sx={{ bgcolor: t.bg, color: t.ink, minHeight: "100vh", fontFamily: t.fontBody }}>
      <Header />
      <Hero />
      <TearDivider />
      <ProblemSection />
      <TearDivider />
      <HowItWorksSection />
      <TearDivider />
      <FeaturesSection />
      <TearDivider />
      <PanelSection />
      <TearDivider />
      <ClosingSection />
      <Footer />
    </Box>
  );
}
