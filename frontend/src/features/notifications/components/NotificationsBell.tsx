import { useState } from "react";
import {
  Badge,
  Box,
  Button,
  CircularProgress,
  IconButton,
  ListItem,
  ListItemText,
  Menu,
  Stack,
  Typography,
} from "@mui/material";
import NotificationsIcon from "@mui/icons-material/Notifications";
import { useAcceptNotification, useDismissNotification, useMyNotifications } from "../hooks/useNotificationsQueries";

export function NotificationsBell() {
  const { data: notifications, isLoading } = useMyNotifications();
  const acceptNotification = useAcceptNotification();
  const dismissNotification = useDismissNotification();
  const [anchorEl, setAnchorEl] = useState<HTMLElement | null>(null);

  const unread = notifications?.filter((n) => !n.isRead) ?? [];

  return (
    <>
      <IconButton onClick={(e) => setAnchorEl(e.currentTarget)} aria-label="Notificações">
        <Badge badgeContent={unread.length} color="error">
          <NotificationsIcon />
        </Badge>
      </IconButton>
      <Menu anchorEl={anchorEl} open={!!anchorEl} onClose={() => setAnchorEl(null)}>
        <Box sx={{ minWidth: 320, maxWidth: 400, px: 2, py: 1 }}>
          <Typography variant="subtitle2" sx={{ fontWeight: 700, mb: 1 }}>
            Convites de evento
          </Typography>

          {isLoading && (
            <Box sx={{ display: "flex", justifyContent: "center", py: 2 }}>
              <CircularProgress size={24} />
            </Box>
          )}

          {!isLoading && unread.length === 0 && (
            <Typography variant="body2" color="text.secondary" sx={{ py: 1 }}>
              Nenhum convite pendente.
            </Typography>
          )}

          {unread.map((notification) => (
            <ListItem key={notification.id} disableGutters sx={{ display: "block", py: 1 }}>
              <ListItemText
                primary={`Você foi convidado para "${notification.tripName}"`}
                slotProps={{ primary: { variant: "body2" } }}
              />
              <Stack direction="row" spacing={1} sx={{ mt: 1 }}>
                <Button
                  size="small"
                  variant="contained"
                  disabled={acceptNotification.isPending}
                  onClick={() => {
                    acceptNotification.mutate(notification.id);
                    setAnchorEl(null);
                  }}
                >
                  Aceitar
                </Button>
                <Button
                  size="small"
                  disabled={dismissNotification.isPending}
                  onClick={() => dismissNotification.mutate(notification.id)}
                >
                  Ignorar
                </Button>
              </Stack>
            </ListItem>
          ))}
        </Box>
      </Menu>
    </>
  );
}
