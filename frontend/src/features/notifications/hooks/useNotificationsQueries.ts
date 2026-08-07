import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import * as notificationsApi from "../api/notificationsApi";
import { tripsKeys } from "../../trips/hooks/useTripsQueries";

export const notificationsKey = ["notifications"] as const;

export function useMyNotifications() {
  return useQuery({
    queryKey: notificationsKey,
    queryFn: notificationsApi.listMyNotifications,
    refetchInterval: 15000,
  });
}

export function useAcceptNotification() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: notificationsApi.acceptNotification,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: notificationsKey });
      queryClient.invalidateQueries({ queryKey: tripsKeys.list });
    },
  });
}

export function useDismissNotification() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: notificationsApi.dismissNotification,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: notificationsKey });
    },
  });
}
