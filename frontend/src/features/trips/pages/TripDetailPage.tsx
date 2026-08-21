import { useRef, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Alert,
  AppBar,
  Avatar,
  Box,
  Button,
  Card,
  CardActionArea,
  Chip,
  CircularProgress,
  Container,
  Grid,
  IconButton,
  List,
  ListItem,
  ListItemAvatar,
  ListItemText,
  Stack,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import ArrowForwardIcon from "@mui/icons-material/ArrowForward";
import PersonAddIcon from "@mui/icons-material/PersonAdd";
import PersonIcon from "@mui/icons-material/Person";
import GroupIcon from "@mui/icons-material/Group";
import DeleteIcon from "@mui/icons-material/Delete";
import ReceiptLongIcon from "@mui/icons-material/ReceiptLong";
import AccountBalanceWalletIcon from "@mui/icons-material/AccountBalanceWallet";
import PieChartIcon from "@mui/icons-material/PieChart";
import BarChartIcon from "@mui/icons-material/BarChart";
import ImageIcon from "@mui/icons-material/Image";
import EditIcon from "@mui/icons-material/Edit";
import { useAuth } from "../../auth/hooks/AuthContext";
import { useDeleteTrip, useRemoveParticipant, useTrip, useUploadTripImage } from "../hooks/useTripsQueries";
import { InviteParticipantDialog } from "../components/InviteParticipantDialog";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { useUserNames } from "../../users/hooks/useUserNames";

function QuickActionCard({
  icon,
  title,
  description,
  onClick,
}: {
  icon: React.ReactNode;
  title: string;
  description: string;
  onClick: () => void;
}) {
  return (
    <Card variant="outlined" sx={{ height: "100%" }}>
      <CardActionArea onClick={onClick} sx={{ height: "100%", p: 2 }}>
        <Stack spacing={1.5} sx={{ height: "100%" }}>
          <Avatar sx={{ bgcolor: "primary.main", color: "primary.contrastText", opacity: 0.9 }}>{icon}</Avatar>
          <Box sx={{ flexGrow: 1 }}>
            <Typography variant="subtitle1" sx={{ fontWeight: 700 }}>
              {title}
            </Typography>
            <Typography variant="body2" color="text.secondary">
              {description}
            </Typography>
          </Box>
          <IconButton
            size="small"
            sx={{ bgcolor: "action.selected", alignSelf: "flex-start" }}
            component="span"
            tabIndex={-1}
          >
            <ArrowForwardIcon fontSize="small" />
          </IconButton>
        </Stack>
      </CardActionArea>
    </Card>
  );
}

export function TripDetailPage() {
  const { tripId } = useParams<{ tripId: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();
  const { data: trip, isLoading } = useTrip(tripId);
  const removeParticipant = useRemoveParticipant(tripId ?? "");
  const deleteTrip = useDeleteTrip();
  const uploadImage = useUploadTripImage(tripId ?? "");
  const [inviteOpen, setInviteOpen] = useState(false);
  const { getName, getAvatarUrl } = useUserNames(trip?.participants.map((p) => p.userId) ?? []);
  const imageInputRef = useRef<HTMLInputElement>(null);

  const handleImageChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;
    uploadImage.mutate(file);
    event.target.value = "";
  };

  if (isLoading) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 10 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (!trip) {
    return (
      <Container maxWidth="sm" sx={{ py: 4 }}>
        <Alert severity="error">Evento não encontrado.</Alert>
      </Container>
    );
  }

  const isAdmin = trip.participants.some((p) => p.userId === user?.userId && p.role === "Admin");

  const handleDelete = () => {
    if (!tripId) return;
    deleteTrip.mutate(tripId, { onSuccess: () => navigate("/") });
  };

  const quickActions = [
    {
      icon: <ReceiptLongIcon />,
      title: "Ver despesas",
      description: "Veja todas as despesas do evento",
      onClick: () => navigate(`/trips/${tripId}/expenses`),
    },
    {
      icon: <AccountBalanceWalletIcon />,
      title: "Acerto de contas",
      description: "Veja quem deve e quem recebe",
      onClick: () => navigate(`/trips/${tripId}/settlements`),
    },
    {
      icon: <PieChartIcon />,
      title: "Dashboard",
      description: "Resumo geral do evento",
      onClick: () => navigate(`/trips/${tripId}/dashboard`),
    },
    {
      icon: <BarChartIcon />,
      title: "Histórico",
      description: "Veja o histórico de movimentações",
      onClick: () => navigate(`/trips/${tripId}/history`),
    },
  ];

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar>
          <IconButton edge="start" onClick={() => navigate("/")} sx={{ mr: 1 }}>
            <ArrowBackIcon />
          </IconButton>
          <Typography variant="h6" sx={{ fontWeight: 700, flexGrow: 1 }}>
            {trip.name}
          </Typography>
          <ThemeToggleButton />
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 4 }}>
        <Stack spacing={3}>
          {(trip.coverImageUrl || isAdmin) && (
            <Box sx={{ position: "relative" }}>
              {trip.coverImageUrl ? (
                <Box
                  component="img"
                  src={trip.coverImageUrl}
                  alt={trip.name}
                  sx={{ width: "100%", height: 180, objectFit: "cover", borderRadius: 2 }}
                />
              ) : (
                isAdmin && (
                  <Box
                    sx={{
                      width: "100%",
                      height: 180,
                      borderRadius: 2,
                      bgcolor: "action.hover",
                      display: "flex",
                      alignItems: "center",
                      justifyContent: "center",
                    }}
                  >
                    <ImageIcon sx={{ fontSize: 40, color: "text.disabled" }} />
                  </Box>
                )
              )}
              {isAdmin && (
                <Button
                  variant="contained"
                  size="small"
                  startIcon={<EditIcon />}
                  onClick={() => imageInputRef.current?.click()}
                  disabled={uploadImage.isPending}
                  sx={{ position: "absolute", bottom: 8, right: 8 }}
                >
                  {uploadImage.isPending ? "Enviando..." : trip.coverImageUrl ? "Trocar imagem" : "Adicionar imagem"}
                </Button>
              )}
              <input
                ref={imageInputRef}
                type="file"
                accept="image/jpeg,image/png,image/webp"
                hidden
                onChange={handleImageChange}
              />
            </Box>
          )}

          {trip.description && <Typography color="text.secondary">{trip.description}</Typography>}

          <Box>
            <Typography variant="subtitle1" sx={{ fontWeight: 700 }}>
              Ações rápidas
            </Typography>
            <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>
              O que você deseja fazer?
            </Typography>
            <Grid container spacing={2}>
              {quickActions.map((action) => (
                <Grid key={action.title} size={{ xs: 6 }}>
                  <QuickActionCard {...action} />
                </Grid>
              ))}
            </Grid>
          </Box>

          {removeParticipant.isError && <Alert severity="error">{getErrorMessage(removeParticipant.error)}</Alert>}

          <Box>
            <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center", mb: 1 }}>
              <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                <GroupIcon color="primary" fontSize="small" />
                <Box>
                  <Typography variant="subtitle1" sx={{ fontWeight: 700 }}>
                    Participantes
                  </Typography>
                  <Typography variant="caption" color="primary.main">
                    {trip.participants.length} participante{trip.participants.length !== 1 ? "s" : ""}
                  </Typography>
                </Box>
              </Stack>
              {isAdmin && (
                <Button size="small" startIcon={<PersonAddIcon />} onClick={() => setInviteOpen(true)}>
                  Convidar
                </Button>
              )}
            </Stack>

            <List disablePadding>
              {trip.participants.map((participant) => (
                <ListItem
                  key={participant.userId}
                  sx={{ bgcolor: "background.paper", borderRadius: 2, mb: 1 }}
                  secondaryAction={
                    isAdmin && participant.userId !== user?.userId ? (
                      <IconButton
                        edge="end"
                        color="error"
                        onClick={() => tripId && removeParticipant.mutate(participant.userId)}
                        disabled={removeParticipant.isPending}
                      >
                        <DeleteIcon fontSize="small" />
                      </IconButton>
                    ) : undefined
                  }
                >
                  <ListItemAvatar>
                    <Avatar src={getAvatarUrl(participant.userId) ?? undefined}>
                      <PersonIcon />
                    </Avatar>
                  </ListItemAvatar>
                  <ListItemText
                    primary={participant.userId === user?.userId ? "Você" : getName(participant.userId)}
                    secondary={
                      <Chip
                        label={participant.role === "Admin" ? "Admin" : "Membro"}
                        size="small"
                        color={participant.role === "Admin" ? "primary" : "default"}
                        sx={{ mt: 0.5 }}
                      />
                    }
                    slotProps={{ secondary: { component: "div" } }}
                  />
                </ListItem>
              ))}
            </List>
          </Box>

          {deleteTrip.isError && <Alert severity="warning">{getErrorMessage(deleteTrip.error)}</Alert>}

          <Button
            fullWidth
            color="error"
            variant="outlined"
            startIcon={<DeleteIcon />}
            onClick={handleDelete}
            disabled={deleteTrip.isPending}
            sx={{ py: 1.25 }}
          >
            Excluir evento
          </Button>
        </Stack>
      </Container>

      {tripId && <InviteParticipantDialog open={inviteOpen} onClose={() => setInviteOpen(false)} tripId={tripId} />}
    </Box>
  );
}
