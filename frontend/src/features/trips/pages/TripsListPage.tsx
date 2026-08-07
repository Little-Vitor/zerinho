import { useState } from "react";
import {
  AppBar,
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
  Typography,
} from "@mui/material";
import AddIcon from "@mui/icons-material/Add";
import { useNavigate } from "react-router-dom";
import { useMyTrips } from "../hooks/useTripsQueries";
import { CreateTripDialog } from "../components/CreateTripDialog";
import { useAuth } from "../../auth/hooks/AuthContext";
import { formatDateOnly } from "../../../shared/utils/formatDate";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { NotificationsBell } from "../../notifications/components/NotificationsBell";

export function TripsListPage() {
  const navigate = useNavigate();
  const { user, logout } = useAuth();
  const { data: trips, isLoading } = useMyTrips();
  const [dialogOpen, setDialogOpen] = useState(false);

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar sx={{ justifyContent: "space-between" }}>
          <Typography variant="h6" sx={{ fontWeight: 700 }}>
            Zerinho
          </Typography>
          <Stack direction="row" spacing={2} sx={{ alignItems: "center" }}>
            <Typography variant="body2" color="text.secondary">
              {user?.name}
            </Typography>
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
            Minhas viagens
          </Typography>
          <Button variant="contained" startIcon={<AddIcon />} onClick={() => setDialogOpen(true)}>
            Nova viagem
          </Button>
        </Stack>

        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        {!isLoading && trips?.length === 0 && (
          <Typography color="text.secondary">
            Você ainda não participa de nenhuma viagem. Crie a primeira!
          </Typography>
        )}

        <Stack spacing={2}>
          {trips?.map((trip) => (
            <Card key={trip.id} variant="outlined">
              <CardActionArea onClick={() => navigate(`/trips/${trip.id}`)}>
                <CardContent>
                  <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }}>
                    <Box>
                      <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
                        {trip.name}
                      </Typography>
                      <Typography variant="body2" color="text.secondary">
                        {trip.startDate ? formatDateOnly(trip.startDate) : "Sem data"}
                        {" · "}
                        {trip.participantCount} participante{trip.participantCount !== 1 ? "s" : ""}
                      </Typography>
                    </Box>
                    {trip.archived && <Chip label="Arquivada" size="small" />}
                  </Stack>
                </CardContent>
              </CardActionArea>
            </Card>
          ))}
        </Stack>
      </Container>

      <CreateTripDialog open={dialogOpen} onClose={() => setDialogOpen(false)} />
    </Box>
  );
}
