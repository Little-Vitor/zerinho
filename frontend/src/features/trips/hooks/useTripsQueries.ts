import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import * as tripsApi from "../api/tripsApi";

export const tripsKeys = {
  list: ["trips"] as const,
  detail: (id: string) => ["trips", id] as const,
};

export const recentInviteesKey = ["recentInvitees"] as const;

export function useMyTrips() {
  return useQuery({ queryKey: tripsKeys.list, queryFn: tripsApi.listMyTrips });
}

export function useTrip(tripId: string | undefined) {
  return useQuery({
    queryKey: tripsKeys.detail(tripId ?? ""),
    queryFn: () => tripsApi.getTripById(tripId!),
    enabled: !!tripId,
  });
}

export function useCreateTrip() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: tripsApi.createTrip,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tripsKeys.list });
    },
  });
}

export function useUpdateTrip(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (payload: tripsApi.UpdateTripPayload) => tripsApi.updateTrip(tripId, payload),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tripsKeys.detail(tripId) });
      queryClient.invalidateQueries({ queryKey: tripsKeys.list });
    },
  });
}

export function useUploadTripImage(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (file: File) => tripsApi.uploadTripImage(tripId, file),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tripsKeys.detail(tripId) });
      queryClient.invalidateQueries({ queryKey: tripsKeys.list });
    },
  });
}

export function useDeleteTrip() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: tripsApi.deleteTrip,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tripsKeys.list });
    },
  });
}

export function useInviteParticipant(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (email?: string) => tripsApi.inviteParticipant(tripId, email),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: recentInviteesKey });
    },
  });
}

export function useRecentInviteesRaw() {
  return useQuery({ queryKey: recentInviteesKey, queryFn: tripsApi.listRecentInvitees });
}

export function useRemoveParticipant(tripId: string) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (participantUserId: string) => tripsApi.removeParticipant(tripId, participantUserId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: tripsKeys.detail(tripId) });
    },
  });
}
