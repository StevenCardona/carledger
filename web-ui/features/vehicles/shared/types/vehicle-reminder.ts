export type ReminderType =
  | "soat"
  | "technomechanical"
  | "tax"
  | "insurance"
  | "oil"
  | "other";

export type ReminderStatus = "pending" | "completed" | "cancelled";

export interface IVehicleReminderApiItem {
  id: string;
  vehicleId: string;
  type: ReminderType | string;
  dueDate: string | null;
  dueOdometer: number | null;
  status: ReminderStatus | string;
  notes: string | null;
}

export interface ICreateReminderBody {
  type: string;
  dueDate: string | null;
  dueOdometer: number | null;
  notes: string | null;
}

export interface IUpdateReminderBody {
  type: string;
  dueDate: string | null;
  dueOdometer: number | null;
  status: string;
  notes: string | null;
}
