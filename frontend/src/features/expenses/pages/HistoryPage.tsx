import { useNavigate, useParams } from "react-router-dom";
import {
  AppBar,
  Box,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  Container,
  IconButton,
  Stack,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import { useTrip } from "../../trips/hooks/useTripsQueries";
import { useAuditLogs } from "../hooks/useExpensesQueries";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { useUserNames } from "../../users/hooks/useUserNames";

const ACTION_LABELS: Record<string, string> = {
  Created: "Criou",
  Updated: "Editou",
  Deleted: "Excluiu",
};

const ACTION_COLORS: Record<string, "success" | "info" | "error"> = {
  Created: "success",
  Updated: "info",
  Deleted: "error",
};

function parseExpenseName(json: string | null): string | undefined {
  if (!json) return undefined;
  try {
    const parsed = JSON.parse(json);
    return parsed.name ?? parsed.Name;
  } catch {
    return undefined;
  }
}

export function HistoryPage() {
  const { tripId } = useParams<{ tripId: string }>();
  const navigate = useNavigate();
  const { data: trip } = useTrip(tripId);
  const { data: logs, isLoading } = useAuditLogs(tripId ?? "");
  const { getName } = useUserNames(logs?.map((l) => l.performedBy) ?? []);

  if (!tripId || !trip) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 10 }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar>
          <IconButton edge="start" onClick={() => navigate(`/trips/${tripId}`)} sx={{ mr: 1 }}>
            <ArrowBackIcon />
          </IconButton>
          <Typography variant="h6" sx={{ fontWeight: 700, flexGrow: 1 }}>
            Histórico — {trip.name}
          </Typography>
          <ThemeToggleButton />
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 4 }}>
        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        {!isLoading && logs?.length === 0 && (
          <Typography color="text.secondary">Nenhuma alteração registrada ainda.</Typography>
        )}

        <Stack spacing={2}>
          {logs?.map((log) => {
            const expenseName = parseExpenseName(log.newValueJson) ?? parseExpenseName(log.oldValueJson);
            return (
              <Card key={log.id} variant="outlined">
                <CardContent>
                  <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }}>
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Chip label={ACTION_LABELS[log.action] ?? log.action} size="small" color={ACTION_COLORS[log.action]} />
                      <Typography variant="body2">
                        despesa "{expenseName ?? log.entityId}"
                      </Typography>
                    </Stack>
                    <Typography variant="caption" color="text.secondary">
                      {new Date(log.createdAt).toLocaleString("pt-BR")}
                    </Typography>
                  </Stack>
                  <Typography variant="caption" color="text.secondary">
                    por {getName(log.performedBy)}
                  </Typography>
                </CardContent>
              </Card>
            );
          })}
        </Stack>
      </Container>
    </Box>
  );
}
