import { useQuery } from "@tanstack/react-query";
import { useRecentInviteesRaw } from "./useTripsQueries";
import { getUsersByEmails } from "../../users/api/usersApi";

export interface RecentInviteeWithName {
  email: string;
  name: string | null;
  avatarUrl: string | null;
}

/**
 * Convidados recentes do usuário logado (vínculo direto pelo InvitedBy no backend —
 * nunca mistura convites de outros usuários), com nome resolvido quando o e-mail
 * já corresponde a uma conta existente.
 */
export function useRecentInvitees() {
  const { data: recent, isLoading: isLoadingRecent } = useRecentInviteesRaw();
  const emails = recent?.map((r) => r.email) ?? [];

  const { data: profiles, isLoading: isLoadingProfiles } = useQuery({
    queryKey: ["recentInviteeProfiles", emails],
    queryFn: () => getUsersByEmails(emails),
    enabled: emails.length > 0,
  });

  const nameByEmail = new Map(profiles?.map((p) => [p.email.toLowerCase(), p.name]));
  const avatarByEmail = new Map(profiles?.map((p) => [p.email.toLowerCase(), p.avatarUrl]));

  const invitees: RecentInviteeWithName[] = (recent ?? []).map((r) => ({
    email: r.email,
    name: nameByEmail.get(r.email.toLowerCase()) ?? null,
    avatarUrl: avatarByEmail.get(r.email.toLowerCase()) ?? null,
  }));

  return { invitees, isLoading: isLoadingRecent || isLoadingProfiles };
}
