import { Box } from "@mui/material";
import { landingTokens as t } from "../tokens";

export function TearDivider() {
  return (
    <Box sx={{ maxWidth: 1080, mx: "auto", px: 3 }}>
      <Box sx={{ borderTop: `1.5px dashed ${t.lineStrong}` }} />
    </Box>
  );
}
