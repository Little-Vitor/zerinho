import { useRef, useState } from "react";
import {
  Alert,
  Avatar,
  Button,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Stack,
  TextField,
} from "@mui/material";
import ImageIcon from "@mui/icons-material/Image";
import { useQueryClient } from "@tanstack/react-query";
import { useCreateTrip, tripsKeys } from "../hooks/useTripsQueries";
import { uploadTripImage } from "../api/tripsApi";
import { getErrorMessage } from "../../../shared/utils/getErrorMessage";

export function CreateTripDialog({ open, onClose }: { open: boolean; onClose: () => void }) {
  const createTrip = useCreateTrip();
  const queryClient = useQueryClient();
  const fileInputRef = useRef<HTMLInputElement>(null);
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [currency, setCurrency] = useState("BRL");
  const [imageFile, setImageFile] = useState<File | null>(null);
  const [imagePreview, setImagePreview] = useState<string | null>(null);

  const handleClose = () => {
    createTrip.reset();
    setName("");
    setDescription("");
    setStartDate("");
    setEndDate("");
    setCurrency("BRL");
    setImageFile(null);
    setImagePreview(null);
    onClose();
  };

  const handleImageChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;
    setImageFile(file);
    setImagePreview(URL.createObjectURL(file));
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
      {
        onSuccess: async (trip) => {
          if (imageFile) {
            try {
              await uploadTripImage(trip.id, imageFile);
              queryClient.invalidateQueries({ queryKey: tripsKeys.list });
            } catch {
              // A imagem falhou ao enviar, mas o evento já foi criado — o usuário pode
              // tentar novamente depois na tela de detalhes.
            }
          }
          handleClose();
        },
      },
    );
  };

  return (
    <Dialog open={open} onClose={handleClose} fullWidth maxWidth="sm">
      <DialogTitle>Criar novo evento</DialogTitle>
      <form onSubmit={handleSubmit}>
        <DialogContent>
          <Stack spacing={2} sx={{ mt: 1 }}>
            {createTrip.isError && <Alert severity="error">{getErrorMessage(createTrip.error)}</Alert>}

            <Stack direction="row" spacing={2} sx={{ alignItems: "center" }}>
              <Avatar variant="rounded" src={imagePreview ?? undefined} sx={{ width: 64, height: 64 }}>
                <ImageIcon />
              </Avatar>
              <Button variant="outlined" onClick={() => fileInputRef.current?.click()}>
                {imageFile ? "Trocar imagem" : "Adicionar imagem"}
              </Button>
              <input
                ref={fileInputRef}
                type="file"
                accept="image/jpeg,image/png,image/webp"
                hidden
                onChange={handleImageChange}
              />
            </Stack>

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
            {createTrip.isPending ? "Criando..." : "Criar evento"}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
}
