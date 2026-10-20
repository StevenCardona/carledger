export interface IVehicleIncomeApiItem {
  id: string;
  vehicleId: string;
  activityId: string;
  amount: number;
  currency: string;
  date: string;
  period: string;
  description: string | null;
  odometer: number | null;
}
