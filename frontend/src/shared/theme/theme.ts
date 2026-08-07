import { createTheme, type ThemeOptions } from "@mui/material/styles";

const sharedOptions: ThemeOptions = {
  typography: {
    fontFamily: "'Inter', 'Roboto', 'Helvetica', 'Arial', sans-serif",
  },
  shape: {
    borderRadius: 12,
  },
};

export const lightTheme = createTheme({
  ...sharedOptions,
  palette: {
    mode: "light",
    primary: { main: "#2E7D6B" },
    secondary: { main: "#F2994A" },
    background: { default: "#F7F8FA", paper: "#FFFFFF" },
  },
});

export const darkTheme = createTheme({
  ...sharedOptions,
  palette: {
    mode: "dark",
    primary: { main: "#4FBF9F" },
    secondary: { main: "#F2994A" },
    background: { default: "#121212", paper: "#1E1E1E" },
  },
});
