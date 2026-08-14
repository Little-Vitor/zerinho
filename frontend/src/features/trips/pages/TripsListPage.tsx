import { useState } from "react";
import {
  AppBar,
  Avatar,
  Badge,
  Box,
  Button,
  Card,
  CardActionArea,
  CardContent,
  Chip,
  CircularProgress,
  Container,
  Stack,
  Toolbar,
  Tooltip,
  Typography,
  alpha,
} from "@mui/material";
import AddIcon from "@mui/icons-material/Add";
import ImageIcon from "@mui/icons-material/Image";
import CheckCircleIcon from "@mui/icons-material/CheckCircle";
import HourglassEmptyIcon from "@mui/icons-material/HourglassEmpty";
import { useNavigate } from "react-router-dom";
import { useMyTrips } from "../hooks/useTripsQueries";
import { useTripsSettledStatus } from "../hooks/useTripsSettledStatus";
import { CreateTripDialog } from "../components/CreateTripDialog";
import { useAuth } from "../../auth/hooks/AuthContext";
import { formatDateOnly } from "../../../shared/utils/formatDate";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { NotificationsBell } from "../../notifications/components/NotificationsBell";
import { useMyProfile } from "../../users/hooks/useMyProfile";

export function TripsListPage() {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const { data: trips, isLoading } = useMyTrips();
  const { data: myProfile } = useMyProfile();
  const { isSettled, isAwaitingConfirmation } = useTripsSettledStatus(trips?.map((t) => t.id) ?? []);
  const [dialogOpen, setDialogOpen] = useState(false);
  const missingPixKey = !!myProfile && !myProfile.pixKey;

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar sx={{ justifyContent: "space-between" }}>
          <Typography variant="h6" sx={{ fontWeight: 700 }}>
            Zerinho
          </Typography>
          <Stack direction="row" spacing={2} sx={{ alignItems: "center" }}>
            <Tooltip title={missingPixKey ? "Você ainda não cadastrou uma chave Pix" : ""}>
              <Badge color="error" badgeContent="!" invisible={!missingPixKey}>
                <Button size="small" onClick={() => navigate("/profile")} sx={{ color: "text.secondary" }}>
                  {user?.name}
                </Button>
              </Badge>
            </Tooltip>
            <NotificationsBell />
            <ThemeToggleButton />
            <Button size="small" onClick={logout}>
              Sair
            </Button>
          </Stack>
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 4 }}>
        <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center", mb: 3 }}>
          <Typography variant="h5" sx={{ fontWeight: 700 }}>
            Meus eventos
          </Typography>
          <Button variant="contained" startIcon={<AddIcon />} onClick={() => setDialogOpen(true)}>
            Criar novo evento
          </Button>
        </Stack>

        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        {!isLoading && trips?.length === 0 && (
          <Typography color="text.secondary">
            Você ainda não participa de nenhum evento. Crie o primeiro!
          </Typography>
        )}

        <Stack spacing={2}>
          {trips?.map((trip) => {
            const settled = isSettled(trip.id);
            const awaitingConfirmation = isAwaitingConfirmation(trip.id);
            return (
              <Card
                key={trip.id}
                variant="outlined"
                sx={
                  settled
                    ? {
                        borderColor: "success.main",
                        bgcolor: (theme) => alpha(theme.palette.success.main, 0.08),
                      }
                    : undefined
                }
              >
                <CardActionArea onClick={() => navigate(`/trips/${trip.id}`)}>
                  <CardContent>
                    <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }} spacing={2}>
                      <Stack direction="row" spacing={2} sx={{ alignItems: "center", minWidth: 0 }}>
                        <Avatar variant="rounded" src={trip.coverImageUrl ?? undefined} sx={{ width: 56, height: 56 }}>
                          <ImageIcon />
                        </Avatar>
                        <Box sx={{ minWidth: 0 }}>
                          <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
                            {trip.name}
                          </Typography>
                          <Typography variant="body2" color="text.secondary">
                            {trip.startDate ? formatDateOnly(trip.startDate) : "Sem data"}
                            {" · "}
                            {trip.participantCount} participante{trip.participantCount !== 1 ? "s" : ""}
                          </Typography>
                        </Box>
                      </Stack>
                      <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                        {settled && (
                          <Chip icon={<CheckCircleIcon />} label="Quitado" size="small" color="success" />
                        )}
                        {!settled && awaitingConfirmation && (
                          <Tooltip title="Algum pagamento foi marcado como pago e está aguardando confirmação de quem recebeu">
                            <HourglassEmptyIcon fontSize="small" color="info" />
                          </Tooltip>
                        )}
                        {trip.archived && <Chip label="Arquivada" size="small" />}
                      </Stack>
                    </Stack>
                  </CardContent>
                </CardActionArea>
              </Card>
            );
          })}
        </Stack>
      </Container>

      <CreateTripDialog open={dialogOpen} onClose={() => setDialogOpen(false)} />
    </Box>
  );
}
