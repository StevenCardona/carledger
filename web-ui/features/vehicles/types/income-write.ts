export interface ICreateIncomeBody {
  amount: number;
  currency: string;
  date: string;
  period: string;
  description: string | null;
  activityId: string | null;
  odometer: number | null;
}

export interface ICreateIncomeResult {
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
