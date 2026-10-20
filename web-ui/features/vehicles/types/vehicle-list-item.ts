export type VehicleClassGroup = "car" | "moto" | "truck";

export type VehicleReminderTone = "success" | "warning" | "destructive" | "info";

/**
 * Client-side shape for the vehicles list until GET /vehicles is wired.
 */
export interface IVehicleListItem {
  id: string;
  plate: string;
  displayName: string;
  modelYear: number;
  makeName: string;
  modelName: string;
  classLabel: string;
  classGroup: VehicleClassGroup;
  activityLabel: string;
  statusLabel: string;
  statusTone: VehicleReminderTone;
  currentOdometer: number;
  consumptionKmPerLiter: number | null;
  monthExpense: number;
  monthIncome: number;
  monthProfit: number;
  currency: string;
}
