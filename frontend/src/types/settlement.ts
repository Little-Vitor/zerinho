export interface Settlement {
  fromUserId: string;
  toUserId: string;
  amount: number;
  paid: boolean;
}

export interface PendingConfirmation {
  id: string;
  fromUserId: string;
  toUserId: string;
  amount: number;
  paidAt: string;
}

export interface SettlementsResult {
  transfers: Settlement[];
  pendingConfirmations: PendingConfirmation[];
}
