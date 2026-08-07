import { useEffect, useState } from "react";
import {
  Alert,
  Button,
  Checkbox,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControlLabel,
  MenuItem,
  Radio,
  RadioGroup,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import type { Participant } from "../../../types/trip";
import type { Expense } from "../../../types/expense";
import { useCategories, useCreateExpense, useUpdateExpense } from "../hooks/useExpensesQueries";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";
import { useUserNames } from "../../users/hooks/useUserNames";

export function ExpenseFormDialog({
  open,
  onClose,
  tripId,
  participants,
  expense,
}: {
  open: boolean;
  onClose: () => void;
  tripId: string;
  participants: Participant[];
  expense?: Expense;
}) {
  const { data: categories } = useCategories(tripId);
  const { getName } = useUserNames(participants.map((p) => p.userId));
  const createExpense = useCreateExpense(tripId);
  const updateExpense = useUpdateExpense(tripId, expense?.id ?? "");
  const mutation = expense ? updateExpense : createExpense;

  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [amount, setAmount] = useState("");
  const [expenseDate, setExpenseDate] = useState(new Date().toISOString().slice(0, 10));
  const [location, setLocation] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [paidBy, setPaidBy] = useState("");
  const [selectedParticipants, setSelectedParticipants] = useState<string[]>([]);
  const [restrictEditToCreator, setRestrictEditToCreator] = useState(false);

  useEffect(() => {
    if (!open) return;
    setName(expense?.name ?? "");
    setDescription(expense?.description ?? "");
    setAmount(expense ? String(expense.amount) : "");
    setExpenseDate(expense?.expenseDate?.slice(0, 10) ?? new Date().toISOString().slice(0, 10));
    setLocation(expense?.location ?? "");
    setCategoryId(expense?.categoryId ?? "");
    setPaidBy(expense?.paidBy ?? participants[0]?.userId ?? "");
    setSelectedParticipants(expense ? expense.participants.map((p) => p.userId) : participants.map((p) => p.userId));
    setRestrictEditToCreator(expense?.restrictEditToCreator ?? false);
  }, [open, expense, participants]);

  const toggleParticipant = (userId: string) => {
    setSelectedParticipants((prev) =>
      prev.includes(userId) ? prev.filter((id) => id !== userId) : [...prev, userId],
    );
  };

  const handleClose = () => {
    mutation.reset();
    onClose();
  };

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    mutation.mutate(
      {
        name,
        description: description || undefined,
        amount: Number(amount),
        expenseDate,
        location: location || undefined,
        categoryId,
        paidBy,
        participantUserIds: selectedParticipants,
        restrictEditToCreator,
      },
      { onSuccess: handleClose },
    );
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <DialogTitle>{expense ? "Editar despesa" : "Nova despesa"}</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {mutation.isError && <Alert severity="error">{getErrorMessage(mutation.error)}</Alert>}
            <TextField label="Nome" value={name} onChange={(e) => setName(e.target.value)} required autoFocus fullWidth />
            <TextField
              label="Descrição"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              fullWidth
              multiline
              minRows={2}
            />
            <Stack direction={{ xs: "column", sm: "row" }} spacing={2}>
              <TextField
                label="Valor"
                type="number"
                slotProps={{ htmlInput: { step: "0.01", min: "0.01" } }}
                value={amount}
                onChange={(e) => setAmount(e.target.value)}
                required
                fullWidth
              />
              <TextField
                label="Data"
                type="date"
                value={expenseDate}
                onChange={(e) => setExpenseDate(e.target.value)}
                required
                fullWidth
                slotProps={{ inputLabel: { shrink: true } }}
              />
            </Stack>
            <TextField label="Local" value={location} onChange={(e) => setLocation(e.target.value)} fullWidth />
            <TextField
              select
              label="Categoria"
              value={categoryId}
              onChange={(e) => setCategoryId(e.target.value)}
              required
              fullWidth
            >
              {categories?.map((category) => (
                <MenuItem key={category.id} value={category.id}>
                  {category.name}
                </MenuItem>
              ))}
            </TextField>
            <Stack spacing={0.5}>
              <Typography variant="subtitle2" color="text.secondary">
                Quem pagou
              </Typography>
              <RadioGroup value={paidBy} onChange={(e) => setPaidBy(e.target.value)}>
                {participants.map((p) => (
                  <FormControlLabel key={p.userId} value={p.userId} control={<Radio />} label={getName(p.userId)} />
                ))}
              </RadioGroup>
            </Stack>
            <Stack spacing={0.5}>
              <Typography variant="subtitle2" color="text.secondary">
                Dividir entre
              </Typography>
              {participants.map((p) => (
                <FormControlLabel
                  key={p.userId}
                  control={
                    <Checkbox
                      checked={selectedParticipants.includes(p.userId)}
                      onChange={() => toggleParticipant(p.userId)}
                    />
                  }
                  label={getName(p.userId)}
                />
              ))}
            </Stack>
            <FormControlLabel
              control={
                <Checkbox
                  checked={restrictEditToCreator}
                  onChange={(e) => setRestrictEditToCreator(e.target.checked)}
                />
              }
              label="Somente quem criou esta despesa pode editá-la"
            />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Cancelar</Button>
          <Button type="submit" variant="contained" disabled={mutation.isPending}>
            {mutation.isPending ? "Salvando..." : "Salvar"}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
