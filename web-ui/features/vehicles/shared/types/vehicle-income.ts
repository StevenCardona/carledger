export interface IVehicleIncomeApiItem {
  id: string;
  vehicleId: string;
  activityId: string | null;
  amount: number;
  currency: string;
  date: string;
  period: string | null;
  description: string | null;
  odometer: number | null;
}
