/** Item from pending-items API (design UX-05). */
export interface IPendingItemApiItem {
  id: string;
  vehicleId: string;
  vehiclePlate: string;
  vehicleName: string;
  conceptCode: string;
  conceptLabel: string;
  title: string | null;
  displayTitle: string;
  dueDate: string | null;
  dueOdometerKm: number | null;
  repeatEveryMonths: number | null;
  repeatEveryKm: number | null;
  estimatedAmount: number | null;
  notifyDaysBefore: number;
  notifyKmBefore: number;
  notes: string | null;
  status: string;
  completedAt: string | null;
  completedExpenseId: string | null;
  urgency: "ok" | "due_soon" | "overdue" | string;
  remainingDays: number | null;
  remainingKm: number | null;
}

export interface ICreatePendingItemBody {
  conceptCode: string;
  title?: string | null;
  dueDate?: string | null;
  dueOdometerKm?: number | null;
  repeatEveryMonths?: number | null;
  repeatEveryKm?: number | null;
  estimatedAmount?: number | null;
  notifyDaysBefore?: number | null;
  notifyKmBefore?: number | null;
  notes?: string | null;
}

export type IUpdatePendingItemBody = ICreatePendingItemBody;

export interface ICompletePendingItemBody {
  amount?: number | null;
  date: string;
  odometerKm?: number | null;
  providerName?: string | null;
  existingExpenseId?: string | null;
}

export interface ICompletePendingItemResult {
  completedItem: IPendingItemApiItem;
  expense: unknown | null;
  nextItem: IPendingItemApiItem | null;
}
