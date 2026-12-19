export interface ICreateFuelLogBody {
  date: string;
  odometer: number;
  gallons: number;
  amount?: number;
  pricePerGallon?: number;
  isFullTank: boolean;
  fullTank?: boolean;
  fuelType: string;
  stationProviderId?: string | null;
}

export interface ICreateFuelLogResult {
  id: string;
  vehicleId: string;
  expenseId: string;
  date: string;
  odometer: number;
  gallons: number;
  pricePerGallon: number;
  amount: number;
  currency: string;
  isFullTank: boolean;
  fuelType: string;
}
