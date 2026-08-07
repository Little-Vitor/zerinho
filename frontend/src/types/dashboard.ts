export interface ParticipantTotal {
  userId: string;
  totalPaid: number;
  totalOwed: number;
}

export interface CategoryTotal {
  categoryId: string;
  categoryName: string;
  total: number;
}

export interface DailyTotal {
  date: string;
  total: number;
}

export interface Dashboard {
  totalAmount: number;
  averagePerParticipant: number;
  totalByParticipant: ParticipantTotal[];
  rankingByPaid: ParticipantTotal[];
  totalByCategory: CategoryTotal[];
  dailyTotals: DailyTotal[];
}

export interface AuditLog {
  id: string;
  entityType: string;
  entityId: string;
  action: string;
  performedBy: string;
  oldValueJson: string | null;
  newValueJson: string | null;
  createdAt: string;
}
