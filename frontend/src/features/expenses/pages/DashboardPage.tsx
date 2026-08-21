import { useNavigate, useParams } from "react-router-dom";
import {
  AppBar,
  Avatar,
  Box,
  Card,
  CardContent,
  CircularProgress,
  Container,
  Grid,
  IconButton,
  Stack,
  Toolbar,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import BalanceIcon from "@mui/icons-material/Balance";
import { BarChart } from "@mui/x-charts/BarChart";
import { PieChart } from "@mui/x-charts/PieChart";
import { useTrip } from "../../trips/hooks/useTripsQueries";
import { useTripDashboard } from "../hooks/useExpensesQueries";
import { formatDateOnly } from "../../../shared/utils/formatDate";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { useUserNames } from "../../users/hooks/useUserNames";
import { useAuth } from "../../auth/hooks/AuthContext";

function formatCurrency(amount: number, currency: string) {
  return new Intl.NumberFormat("pt-BR", { style: "currency", currency }).format(amount);
}

function StatCard({ label, value }: { label: string; value: string }) {
  return (
    <Card variant="outlined">
      <CardContent>
        <Typography variant="body2" color="text.secondary">
          {label}
        </Typography>
        <Typography variant="h6" sx={{ fontWeight: 700 }}>
          {value}
        </Typography>
      </CardContent>
    </Card>
  );
}

export function DashboardPage() {
  const { tripId } = useParams<{ tripId: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();
  const { data: trip } = useTrip(tripId);
  const { data: dashboard, isLoading } = useTripDashboard(tripId ?? "");
  const { getName, getAvatarUrl } = useUserNames(dashboard?.rankingByPaid.map((p) => p.userId) ?? []);

  const myTotals = dashboard?.totalByParticipant.find((p) => p.userId === user?.userId);
  const myBalance = myTotals ? myTotals.totalPaid - myTotals.totalOwed : 0;

  if (!tripId || !trip) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 10 }}>
        <CircularProgress />
      </Box>
    );
  }

  const currency = trip.currency;

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar>
          <IconButton edge="start" onClick={() => navigate(`/trips/${tripId}`)} sx={{ mr: 1 }}>
            <ArrowBackIcon />
          </IconButton>
          <Typography variant="h6" sx={{ fontWeight: 700, flexGrow: 1 }}>
            Dashboard — {trip.name}
          </Typography>
          <ThemeToggleButton />
        </Toolbar>
      </AppBar>

      <Container maxWidth="md" sx={{ py: 4 }}>
        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        {dashboard && (
          <Stack spacing={3}>
            {myTotals && (
              <Card variant="outlined">
                <CardContent>
                  <Typography variant="subtitle1" sx={{ fontWeight: 600, mb: 2 }}>
                    Seu resumo
                  </Typography>
                  <Grid container spacing={2}>
                    <Grid size={{ xs: 6, sm: 3 }}>
                      <Typography variant="body2" color="text.secondary">
                        Você gastou
                      </Typography>
                      <Typography variant="h6" sx={{ fontWeight: 700 }}>
                        {formatCurrency(myTotals.totalOwed, currency)}
                      </Typography>
                    </Grid>
                    <Grid size={{ xs: 6, sm: 3 }}>
                      <Typography variant="body2" color="text.secondary">
                        Você pagou
                      </Typography>
                      <Typography variant="h6" sx={{ fontWeight: 700 }}>
                        {formatCurrency(myTotals.totalPaid, currency)}
                      </Typography>
                    </Grid>
                    <Grid size={{ xs: 6, sm: 3 }}>
                      <Typography variant="body2" color="text.secondary">
                        Total do evento
                      </Typography>
                      <Typography variant="h6" sx={{ fontWeight: 700 }}>
                        {formatCurrency(dashboard.totalAmount, currency)}
                      </Typography>
                    </Grid>
                    <Grid size={{ xs: 6, sm: 3 }}>
                      <Stack direction="row" spacing={0.5} sx={{ alignItems: "center" }}>
                        <BalanceIcon
                          fontSize="small"
                          color={myBalance > 0 ? "success" : myBalance < 0 ? "error" : "action"}
                        />
                        <Typography variant="body2" color="text.secondary">
                          Seu saldo
                        </Typography>
                      </Stack>
                      <Typography
                        variant="h6"
                        sx={{
                          fontWeight: 700,
                          color:
                            myBalance > 0 ? "success.main" : myBalance < 0 ? "error.main" : "text.primary",
                        }}
                      >
                        {myBalance === 0 ? "Quitado" : formatCurrency(Math.abs(myBalance), currency)}
                      </Typography>
                      {myBalance !== 0 && (
                        <Typography variant="caption" color="text.secondary">
                          {myBalance > 0 ? "a receber" : "a pagar"}
                        </Typography>
                      )}
                    </Grid>
                  </Grid>
                </CardContent>
              </Card>
            )}

            <Grid container spacing={2}>
              <Grid size={{ xs: 6 }}>
                <StatCard label="Total gasto por todos" value={formatCurrency(dashboard.totalAmount, currency)} />
              </Grid>
              <Grid size={{ xs: 6 }}>
                <StatCard label="Média por participante" value={formatCurrency(dashboard.averagePerParticipant, currency)} />
              </Grid>
            </Grid>

            <Card variant="outlined">
              <CardContent>
                <Typography variant="subtitle1" sx={{ fontWeight: 600, mb: 2 }}>
                  Gastos por categoria
                </Typography>
                {dashboard.totalByCategory.length > 0 ? (
                  <PieChart
                    height={260}
                    series={[
                      {
                        data: dashboard.totalByCategory.map((c) => ({
                          id: c.categoryId,
                          label: c.categoryName,
                          value: c.total,
                        })),
                        innerRadius: 40,
                      },
                    ]}
                  />
                ) : (
                  <Typography color="text.secondary">Nenhuma despesa registrada ainda.</Typography>
                )}
              </CardContent>
            </Card>

            <Card variant="outlined">
              <CardContent>
                <Typography variant="subtitle1" sx={{ fontWeight: 600, mb: 2 }}>
                  Gastos por dia
                </Typography>
                {dashboard.dailyTotals.length > 0 ? (
                  <BarChart
                    height={260}
                    xAxis={[{ data: dashboard.dailyTotals.map((d) => formatDateOnly(d.date)), scaleType: "band" }]}
                    series={[{ data: dashboard.dailyTotals.map((d) => d.total), label: "Gastos" }]}
                  />
                ) : (
                  <Typography color="text.secondary">Nenhuma despesa registrada ainda.</Typography>
                )}
              </CardContent>
            </Card>

            <Card variant="outlined">
              <CardContent>
                <Typography variant="subtitle1" sx={{ fontWeight: 600, mb: 2 }}>
                  Ranking de quem mais pagou
                </Typography>
                <Stack spacing={1}>
                  {dashboard.rankingByPaid.map((p, index) => (
                    <Stack key={p.userId} direction="row" sx={{ justifyContent: "space-between", alignItems: "center" }}>
                      <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                        <Avatar src={getAvatarUrl(p.userId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                          {getName(p.userId)[0]?.toUpperCase()}
                        </Avatar>
                        <Typography variant="body2">
                          {index + 1}º — {getName(p.userId)}
                        </Typography>
                      </Stack>
                      <Typography variant="body2" sx={{ fontWeight: 600 }}>
                        {formatCurrency(p.totalPaid, currency)}
                      </Typography>
                    </Stack>
                  ))}
                </Stack>
              </CardContent>
            </Card>
          </Stack>
        )}
      </Container>
    </Box>
  );
}
