import { tripApiClient } from "../../../shared/api/axiosInstance";
import type { Invitation, RecentInvitee, Trip, TripSummary } from "../../../types/trip";

export interface CreateTripPayload {
  name: string;
  description?: string;
  startDate?: string;
  endDate?: string;
  currency: string;
}

export interface UpdateTripPayload extends CreateTripPayload {
  coverImageUrl?: string;
}

export async function listMyTrips(): Promise<TripSummary[]> {
  const { data } = await tripApiClient.get<TripSummary[]>("/trips");
  return data;
}

export async function getTripById(tripId: string): Promise<Trip> {
  const { data } = await tripApiClient.get<Trip>(`/trips/${tripId}`);
  return data;
}

export async function createTrip(payload: CreateTripPayload): Promise<Trip> {
  const { data } = await tripApiClient.post<Trip>("/trips", payload);
  return data;
}

export async function updateTrip(tripId: string, payload: UpdateTripPayload): Promise<Trip> {
  const { data } = await tripApiClient.put<Trip>(`/trips/${tripId}`, payload);
  return data;
}

export async function deleteTrip(tripId: string): Promise<void> {
  await tripApiClient.delete(`/trips/${tripId}`);
}

export async function uploadTripImage(tripId: string, file: File): Promise<Trip> {
  const formData = new FormData();
  formData.append("file", file);
  const { data } = await tripApiClient.post<Trip>(`/trips/${tripId}/image`, formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return data;
}

export async function inviteParticipant(tripId: string, email?: string): Promise<Invitation> {
  const { data } = await tripApiClient.post<Invitation>(`/trips/${tripId}/invitations`, {
    email: email || null,
  });
  return data;
}

export async function acceptInvitation(token: string): Promise<Trip> {
  const { data } = await tripApiClient.post<Trip>("/trips/invitations/accept", { token });
  return data;
}

export async function notifyInvitation(token: string): Promise<void> {
  await tripApiClient.post("/trips/invitations/notify", { token });
}

export async function listRecentInvitees(): Promise<RecentInvitee[]> {
  const { data } = await tripApiClient.get<RecentInvitee[]>("/trips/invitations/recent");
  return data;
}

export async function removeParticipant(tripId: string, participantUserId: string): Promise<void> {
  await tripApiClient.delete(`/trips/${tripId}/participants/${participantUserId}`);
}
