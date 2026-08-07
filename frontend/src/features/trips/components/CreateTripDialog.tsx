import { useState } from "react";
import {
  Alert,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  TextField,
} from "@mui/material";
import { useCreateTrip } from "../hooks/useTripsQueries";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";

export function CreateTripDialog({ open, onClose }: { open: boolean; onClose: () => void }) {
  const createTrip = useCreateTrip();
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [currency, setCurrency] = useState("BRL");

  const handleClose = () => {
    createTrip.reset();
    setName("");
    setDescription("");
    setStartDate("");
    setEndDate("");
    setCurrency("BRL");
    onClose();
  };

  const handleSubmit = (event: React.FormEvent) => {
    event.preventDefault();
    createTrip.mutate(
      {
        name,
        description: description || undefined,
        startDate: startDate || undefined,
        endDate: endDate || undefined,
        currency,
      },
      { onSuccess: handleClose },
    );
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <DialogTitle>Nova viagem</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {createTrip.isError && <Alert severity="error">{getErrorMessage(createTrip.error)}</Alert>}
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
                label="Data de início"
                type="date"
                value={startDate}
                onChange={(e) => setStartDate(e.target.value)}
                fullWidth
                slotProps={{ inputLabel: { shrink: true } }}
              />
              <TextField
                label="Data de término"
                type="date"
                value={endDate}
                onChange={(e) => setEndDate(e.target.value)}
                fullWidth
                slotProps={{ inputLabel: { shrink: true } }}
              />
            </Stack>
            <TextField label="Moeda" value={currency} onChange={(e) => setCurrency(e.target.value.toUpperCase())} fullWidth />
          </Stack>
        </DialogContent>
        <DialogActions>
          <Button onClick={handleClose}>Cancelar</Button>
          <Button type="submit" variant="contained" disabled={createTrip.isPending}>
            {createTrip.isPending ? "Criando..." : "Criar viagem"}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
