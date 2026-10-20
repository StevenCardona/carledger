/**
 * Payload from GET /vehicles/{id}/summary.
 */
export interface IVehicleSummaryApiItem {
  from: string;
  to: string;
  totalExpenses: number;
  totalIncomes: number;
  profit: number;
  currency: string;
  kmDriven: number;
  costPerKm: number | null;
  fuelConsumptionKmPerGallon: number | null;
}
