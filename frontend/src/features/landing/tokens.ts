// Visual tokens for the marketing landing page. Deliberately separate from
// the app's own theme (shared/theme/theme.ts) - this page always renders
// on a dark navy stage with off-white "paper" cards, regardless of the
// user's light/dark preference inside the app itself.
export const landingTokens = {
  bg: "#090D19",
  ink: "#F3F6FF",
  muted: "#CFE7FF",
  mutedDark: "#93A8C9",
  line: "rgba(255, 255, 255, 0.14)",
  lineStrong: "rgba(255, 255, 255, 0.22)",

  primary: "#BEF3DF",
  primaryDark: "#9BE0C4",
  onPrimary: "#0B0F1E",

  brand: "#5E66F2",
  brandDark: "#4348CC",

  stampBg: "#AEB9F2",
  stampInk: "#1E2360",
  stampBorder: "#5E66F2",

  surface: "#F7FFFC",
  surfaceInk: "#10152A",
  surfaceMuted: "#5B6478",
  surfaceLine: "#E4E7EE",
  surfaceLineStrong: "#CBD0DC",
  surfacePrimary: "#0F6E4C",
  surfacePrimaryTint: "#E1F5EC",

  shadow: "rgba(0, 0, 0, 0.55)",

  fontDisplay: "'Big Shoulders Display', 'Arial Narrow', sans-serif",
  fontBody: "'Inter', 'Helvetica Neue', Arial, sans-serif",
  fontMono: "'IBM Plex Mono', 'SFMono-Regular', Consolas, monospace",
} as const;

export const GOOGLE_FONTS_HREF =
  "https://fonts.googleapis.com/css2?family=Big+Shoulders+Display:wght@600;700;800&family=Inter:wght@400;500;600;700;800&family=IBM+Plex+Mono:wght@400;500;600&display=swap";
