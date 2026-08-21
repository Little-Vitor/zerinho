import { createTheme, type ThemeOptions } from "@mui/material/styles";

const sharedOptions: ThemeOptions = {
  typography: {
    fontFamily: "'Inter', 'Roboto', 'Helvetica', 'Arial', sans-serif",
  },
  shape: {
    borderRadius: 12,
  },
};

// Cores espelhadas de frontend/src/features/landing/tokens.ts para manter a
// identidade visual da landing page também dentro do app. O modo dark usa a
// paleta "palco" da landing (navy + indigo + menta); o modo light usa a
// paleta "cartão" que a própria landing já usa para a área clara do mockup
// (branco + indigo + verde), então ambos os modos vêm da mesma marca.
export const lightTheme = createTheme({
  ...sharedOptions,
  palette: {
    mode: "light",
    primary: { main: "#5E66F2", dark: "#4348CC", contrastText: "#FFFFFF" },
    secondary: { main: "#0F6E4C" },
    background: { default: "#F5F6FB", paper: "#FFFFFF" },
    text: { primary: "#10152A", secondary: "#5B6478" },
    divider: "#E4E7EE",
  },
});

export const darkTheme = createTheme({
  ...sharedOptions,
  palette: {
    mode: "dark",
    primary: { main: "#5E66F2", dark: "#4348CC", contrastText: "#FFFFFF" },
    secondary: { main: "#BEF3DF", contrastText: "#0B0F1E" },
    background: { default: "#090D19", paper: "#10152A" },
    text: { primary: "#F3F6FF", secondary: "#CFE7FF" },
    divider: "rgba(255, 255, 255, 0.14)",
  },
});
