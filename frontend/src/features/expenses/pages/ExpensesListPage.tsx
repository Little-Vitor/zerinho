import { useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import {
  Alert,
  AppBar,
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  Container,
  IconButton,
  Stack,
  Toolbar,
  Tooltip,
  Typography,
} from "@mui/material";
import ArrowBackIcon from "@mui/icons-material/ArrowBack";
import AddIcon from "@mui/icons-material/Add";
import EditIcon from "@mui/icons-material/Edit";
import DeleteIcon from "@mui/icons-material/Delete";
import PictureAsPdfIcon from "@mui/icons-material/PictureAsPdf";
import TableChartIcon from "@mui/icons-material/TableChart";
import { useAuth } from "../../auth/hooks/AuthContext";
import { useTrip } from "../../trips/hooks/useTripsQueries";
import { useDeleteExpense, useExpensesByTrip } from "../hooks/useExpensesQueries";
import { ExpenseFormDialog } from "../components/ExpenseFormDialog";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { formatDateOnly } from "../../../shared/utils/formatDate";
import { ThemeToggleButton } from "../../../shared/components/ThemeToggleButton";
import { exportExpensesToCsv, exportExpensesToPdf } from "../utils/exportExpenses";
import type { Expense } from "../../../types/expense";

function formatCurrency(amount: number, currency: string) {
  return new Intl.NumberFormat("pt-BR", { style: "currency", currency }).format(amount);
}

export function ExpensesListPage() {
  const { tripId } = useParams<{ tripId: string }>();
  const navigate = useNavigate();
  const { user } = useAuth();
  const { data: trip } = useTrip(tripId);
  const { data: expenses, isLoading } = useExpensesByTrip(tripId ?? "");
  const deleteExpense = useDeleteExpense(tripId ?? "");
  const [dialogOpen, setDialogOpen] = useState(false);
  const [editingExpense, setEditingExpense] = useState<Expense | undefined>(undefined);

  if (!tripId || !trip) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", py: 10 }}>
        <CircularProgress />
      </Box>
    );
  }

  const openCreateDialog = () => {
    setEditingExpense(undefined);
    setDialogOpen(true);
  };

  const openEditDialog = (expense: Expense) => {
    setEditingExpense(expense);
    setDialogOpen(true);
  };

  const canEditExpense = (expense: Expense) =>
    !expense.restrictEditToCreator || expense.createdBy === user?.userId;

  return (
    <Box sx={{ minHeight: "100vh", bgcolor: "background.default" }}>
      <AppBar position="static" color="transparent" elevation={0} sx={{ borderBottom: 1, borderColor: "divider" }}>
        <Toolbar>
          <IconButton edge="start" onClick={() => navigate(`/trips/${tripId}`)} sx={{ mr: 1 }}>
            <ArrowBackIcon />
          </IconButton>
          <Typography variant="h6" sx={{ fontWeight: 700, flexGrow: 1 }}>
            Despesas — {trip.name}
          </Typography>
          <ThemeToggleButton />
        </Toolbar>
      </AppBar>

      <Container maxWidth="sm" sx={{ py: 4 }}>
        <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "center", mb: 3, flexWrap: "wrap", gap: 1 }}>
          <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
            {expenses?.length ?? 0} despesa{expenses?.length !== 1 ? "s" : ""}
          </Typography>
          <Stack direction="row" spacing={1}>
            <Button
              size="small"
              variant="outlined"
              startIcon={<PictureAsPdfIcon />}
              disabled={!expenses?.length}
              onClick={() => exportExpensesToPdf(trip.name, expenses ?? [], trip.currency)}
            >
              PDF
            </Button>
            <Button
              size="small"
              variant="outlined"
              startIcon={<TableChartIcon />}
              disabled={!expenses?.length}
              onClick={() => exportExpensesToCsv(trip.name, expenses ?? [], trip.currency)}
            >
              Excel
            </Button>
            <Button variant="contained" startIcon={<AddIcon />} onClick={openCreateDialog}>
              Nova despesa
            </Button>
          </Stack>
        </Stack>

        {deleteExpense.isError && <Alert severity="error" sx={{ mb: 2 }}>{getErrorMessage(deleteExpense.error)}</Alert>}

        {isLoading && (
          <Box sx={{ display: "flex", justifyContent: "center", py: 6 }}>
            <CircularProgress />
          </Box>
        )}

        <Stack spacing={2}>
          {expenses?.map((expense) => (
            <Card key={expense.id} variant="outlined">
              <CardContent>
                <Stack direction="row" sx={{ justifyContent: "space-between", alignItems: "flex-start" }}>
                  <Box>
                    <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>
                      {expense.name}
                    </Typography>
                    <Typography variant="body2" color="text.secondary">
                      {formatDateOnly(expense.expenseDate)}
                      {" · "}
                      {expense.participants.length} participante{expense.participants.length !== 1 ? "s" : ""}
                    </Typography>
                    {expense.pendingSync && (
                      <Chip label="Aguardando sincronização" size="small" color="warning" variant="outlined" sx={{ mt: 0.5 }} />
                    )}
                  </Box>
                  <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                    <Chip label={formatCurrency(expense.amount, trip.currency)} size="small" color="primary" />
                    <Tooltip title={canEditExpense(expense) ? "" : "Somente quem criou a despesa pode editá-la"}>
                      <span>
                        <IconButton size="small" onClick={() => openEditDialog(expense)} disabled={!canEditExpense(expense)}>
                          <EditIcon fontSize="small" />
                        </IconButton>
                      </span>
                    </Tooltip>
                    <IconButton size="small" onClick={() => deleteExpense.mutate(expense.id)}>
                      <DeleteIcon fontSize="small" />
                    </IconButton>
                  </Stack>
                </Stack>
              </CardContent>
            </Card>
          ))}
        </Stack>

        {!isLoading && expenses?.length === 0 && (
          <Typography color="text.secondary">Nenhuma despesa registrada ainda.</Typography>
        )}
      </Container>

      <ExpenseFormDialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        tripId={tripId}
        participants={trip.participants}
        expense={editingExpense}
      />
    </Box>
  );
}
