import { tripApiClient } from "../../../shared/api/axiosInstance";
import type { Trip } from "../../../types/trip";
import type { TripNotification } from "../../../types/notification";

export async function listMyNotifications(): Promise<TripNotification[]> {
  const { data } = await tripApiClient.get<TripNotification[]>("/notifications");
  return data;
}

export async function acceptNotification(notificationId: string): Promise<Trip> {
  const { data } = await tripApiClient.post<Trip>(`/notifications/${notificationId}/accept`);
  return data;
}

export async function dismissNotification(notificationId: string): Promise<void> {
  await tripApiClient.post(`/notifications/${notificationId}/dismiss`);
}
