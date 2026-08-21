import { userApiClient } from "../../../shared/api/axiosInstance";
import type { UserProfile } from "../../../types/user";

export interface UpdateMyProfilePayload {
  name: string;
  avatarUrl?: string | null;
  pixKey?: string | null;
}

export async function getMyProfile(): Promise<UserProfile> {
  const { data } = await userApiClient.get<UserProfile>("/users/me");
  return data;
}

export async function updateMyProfile(payload: UpdateMyProfilePayload): Promise<UserProfile> {
  const { data } = await userApiClient.put<UserProfile>("/users/me", payload);
  return data;
}

export async function uploadMyAvatar(file: File): Promise<UserProfile> {
  const formData = new FormData();
  formData.append("file", file);
  const { data } = await userApiClient.post<UserProfile>("/users/me/avatar", formData, {
    headers: { "Content-Type": "multipart/form-data" },
  });
  return data;
}

export async function getUsersByIds(ids: string[]): Promise<UserProfile[]> {
  if (ids.length === 0) return [];
  const { data } = await userApiClient.get<UserProfile[]>("/users", {
    params: { ids: ids.join(",") },
  });
  return data;
}

export async function getUsersByEmails(emails: string[]): Promise<UserProfile[]> {
  if (emails.length === 0) return [];
  const { data } = await userApiClient.get<UserProfile[]>("/users/by-emails", {
    params: { emails: emails.join(",") },
  });
  return data;
}
