import { useQuery } from "@tanstack/react-query";
import { getUsersByIds } from "../api/usersApi";

/** Busca os perfis de uma lista de userIds e retorna um mapa userId -> nome de exibição. */
export function useUserNames(userIds: string[]) {
  const uniqueIds = Array.from(new Set(userIds)).sort();

  const { data, isLoading } = useQuery({
    queryKey: ["userNames", uniqueIds],
    queryFn: () => getUsersByIds(uniqueIds),
    enabled: uniqueIds.length > 0,
  });

  const nameByUserId = new Map(data?.map((profile) => [profile.id, profile.name]));

  const getName = (userId: string) => nameByUserId.get(userId) ?? userId;

  return { getName, isLoading };
}
