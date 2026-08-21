import { useEffect, useRef, useState } from "react";
import {
  Alert,
  Avatar,
  Box,
  Button,
  Checkbox,
  Chip,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  FormControlLabel,
  IconButton,
  MenuItem,
  Radio,
  RadioGroup,
  Stack,
  TextField,
  Typography,
} from "@mui/material";
import AttachFileIcon from "@mui/icons-material/AttachFile";
import PictureAsPdfIcon from "@mui/icons-material/PictureAsPdf";
import CloseIcon from "@mui/icons-material/Close";
import type { Participant } from "../../../types/trip";
import type { Expense } from "../../../types/expense";
import {
  useAttachments,
  useCategories,
  useCreateExpense,
  useUpdateExpense,
  useUploadAttachment,
} from "../hooks/useExpensesQueries";
import { uploadAttachment as uploadAttachmentDirect } from "../api/expensesApi";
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
  const { getName, getAvatarUrl } = useUserNames(participants.map((p) => p.userId));
  const createExpense = useCreateExpense(tripId);
  const updateExpense = useUpdateExpense(tripId, expense?.id ?? "");
  const mutation = expense ? updateExpense : createExpense;
  const { data: attachments } = useAttachments(expense?.id ?? "");
  const uploadAttachment = useUploadAttachment(expense?.id ?? "");
  const attachmentInputRef = useRef<HTMLInputElement>(null);

  const [name, setName] = useState("");
  const [description, setDescription] = useState("");
  const [amount, setAmount] = useState("");
  const [expenseDate, setExpenseDate] = useState(new Date().toISOString().slice(0, 10));
  const [location, setLocation] = useState("");
  const [categoryId, setCategoryId] = useState("");
  const [paidBy, setPaidBy] = useState("");
  const [selectedParticipants, setSelectedParticipants] = useState<string[]>([]);
  const [restrictEditToCreator, setRestrictEditToCreator] = useState(false);
  const [pendingAttachments, setPendingAttachments] = useState<File[]>([]);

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
    setPendingAttachments([]);
  }, [open, expense, participants]);

  const handleAttachmentFilesSelected = (event: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(event.target.files ?? []);
    if (files.length === 0) return;

    if (expense && !expense.pendingSync) {
      files.forEach((file) => uploadAttachment.mutate(file));
    } else {
      setPendingAttachments((prev) => [...prev, ...files]);
    }
    event.target.value = "";
  };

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
      {
        onSuccess: async (createdExpense) => {
          if (!expense && pendingAttachments.length > 0 && !createdExpense.pendingSync) {
            for (const file of pendingAttachments) {
              try {
                await uploadAttachmentDirect(createdExpense.id, file);
              } catch {
                // A despesa já foi criada — se algum anexo falhar, o usuário pode
                // adicioná-lo de novo depois pela edição da despesa.
              }
            }
          }
          handleClose();
        },
      },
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
                  <FormControlLabel
                    key={p.userId}
                    value={p.userId}
                    control={<Radio />}
                    label={
                      <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                        <Avatar src={getAvatarUrl(p.userId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                          {getName(p.userId)[0]?.toUpperCase()}
                        </Avatar>
                        <Typography variant="body2">{getName(p.userId)}</Typography>
                      </Stack>
                    }
                  />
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
                  label={
                    <Stack direction="row" spacing={1} sx={{ alignItems: "center" }}>
                      <Avatar src={getAvatarUrl(p.userId) ?? undefined} sx={{ width: 24, height: 24, fontSize: 12 }}>
                        {getName(p.userId)[0]?.toUpperCase()}
                      </Avatar>
                      <Typography variant="body2">{getName(p.userId)}</Typography>
                    </Stack>
                  }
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

            <Stack spacing={1}>
              <Typography variant="subtitle2" color="text.secondary">
                Comprovantes
              </Typography>
              {uploadAttachment.isError && (
                <Alert severity="error">{getErrorMessage(uploadAttachment.error)}</Alert>
              )}
              <Stack direction="row" spacing={1} sx={{ flexWrap: "wrap", gap: 1 }}>
                {attachments?.map((attachment) => (
                  <Chip
                    key={attachment.id}
                    component="a"
                    href={attachment.fileUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    clickable
                    avatar={
                      attachment.contentType === "application/pdf" ? (
                        <Avatar>
                          <PictureAsPdfIcon fontSize="small" />
                        </Avatar>
                      ) : (
                        <Avatar src={attachment.fileUrl} variant="circular" />
                      )
                    }
                    label={attachment.fileName}
                  />
                ))}
                {pendingAttachments.map((file, index) => (
                  <Chip
                    key={`${file.name}-${index}`}
                    icon={<AttachFileIcon />}
                    label={file.name}
                    onDelete={() =>
                      setPendingAttachments((prev) => prev.filter((_, i) => i !== index))
                    }
                    deleteIcon={<CloseIcon />}
                    variant="outlined"
                  />
                ))}
              </Stack>
              <Box>
                <Button
                  size="small"
                  variant="outlined"
                  startIcon={<AttachFileIcon />}
                  onClick={() => attachmentInputRef.current?.click()}
                  disabled={uploadAttachment.isPending}
                >
                  Adicionar comprovante
                </Button>
                <input
                  ref={attachmentInputRef}
                  type="file"
                  accept="image/jpeg,image/png,image/webp,application/pdf"
                  multiple
                  hidden
                  onChange={handleAttachmentFilesSelected}
                />
              </Box>
            </Stack>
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
