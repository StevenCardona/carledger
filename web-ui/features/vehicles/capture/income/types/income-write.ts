export interface ICreateIncomeBody {
  amount: number;
  currency: string;
  date: string;
  period?: string | null;
  description: string | null;
  activityId?: string | null;
  odometer?: number | null;
}

export interface ICreateIncomeResult {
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
