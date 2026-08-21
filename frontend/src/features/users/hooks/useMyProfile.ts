import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import * as usersApi from "../api/usersApi";

export const myProfileKey = ["myProfile"] as const;

export function useMyProfile() {
  return useQuery({ queryKey: myProfileKey, queryFn: usersApi.getMyProfile });
}

export function useUpdateMyProfile() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: usersApi.updateMyProfile,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: myProfileKey });
    },
  });
}

export function useUploadMyAvatar() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: usersApi.uploadMyAvatar,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: myProfileKey });
    },
  });
}
