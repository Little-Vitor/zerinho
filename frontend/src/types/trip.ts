export interface Participant {
  userId: string;
  role: string;
  joinedAt: string;
}

export interface Trip {
  id: string;
  name: string;
  description: string | null;
  startDate: string | null;
  endDate: string | null;
  coverImageUrl: string | null;
  currency: string;
  createdBy: string;
  archived: boolean;
  participants: Participant[];
}

export interface TripSummary {
  id: string;
  name: string;
  startDate: string | null;
  endDate: string | null;
  coverImageUrl: string | null;
  currency: string;
  archived: boolean;
  participantCount: number;
}

export interface Invitation {
  id: string;
  email: string | null;
  status: string;
  expiresAt: string;
  token: string;
}

export interface RecentInvitee {
  email: string;
  invitedAt: string;
}
