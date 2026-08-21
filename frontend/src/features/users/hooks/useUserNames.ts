import { useQuery } from "@tanstack/react-query";
import { getUsersByIds } from "../api/usersApi";

/** Busca os perfis de uma lista de userIds e retorna mapas userId -> nome/chave Pix. */
export function useUserNames(userIds: string[]) {
  const uniqueIds = Array.from(new Set(userIds)).sort();

  const { data, isLoading } = useQuery({
    queryKey: ["userNames", uniqueIds],
    queryFn: () => getUsersByIds(uniqueIds),
    enabled: uniqueIds.length > 0,
  });

  const nameByUserId = new Map(data?.map((profile) => [profile.id, profile.name]));
  const pixKeyByUserId = new Map(data?.map((profile) => [profile.id, profile.pixKey]));
  const avatarByUserId = new Map(data?.map((profile) => [profile.id, profile.avatarUrl]));

  const getName = (userId: string) => nameByUserId.get(userId) ?? userId;
  const getPixKey = (userId: string) => pixKeyByUserId.get(userId) ?? null;
  const getAvatarUrl = (userId: string) => avatarByUserId.get(userId) ?? null;

  return { getName, getPixKey, getAvatarUrl, isLoading };
}
