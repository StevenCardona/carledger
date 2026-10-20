export type RecurringCostCategory =
  | "soat"
  | "technomechanical"
  | "tax"
  | "insurance";

export type RecurringCostFrequency = "yearly" | "monthly" | "once";

export interface IVehicleRecurringCostApiItem {
  id: string;
  vehicleId: string;
  category: RecurringCostCategory | string;
  estimatedAmount: number;
  currency: string;
  dueDate: string;
  frequency: RecurringCostFrequency | string;
}

export interface ICreateRecurringCostBody {
  category: string;
  estimatedAmount: number;
  currency: string;
  dueDate: string;
  frequency: string;
}
