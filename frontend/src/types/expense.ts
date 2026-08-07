export interface ExpenseParticipant {
  userId: string;
  shareAmount: number;
}

export interface Expense {
  id: string;
  tripId: string;
  name: string;
  description: string | null;
  amount: number;
  expenseDate: string;
  location: string | null;
  categoryId: string;
  paidBy: string;
  createdBy: string;
  settled: boolean;
  restrictEditToCreator: boolean;
  participants: ExpenseParticipant[];
  pendingSync?: boolean;
}

export interface Category {
  id: string;
  name: string;
  icon: string;
  color: string;
  tripId?: string | null;
  isDefault?: boolean;
}

export interface Attachment {
  id: string;
  fileUrl: string;
  fileName: string;
  contentType: string;
  uploadedAt: string;
}
