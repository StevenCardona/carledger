export interface ICreateFuelLogBody {
  date: string;
  odometer: number;
  gallons: number;
  pricePerGallon: number;
  isFullTank: boolean;
  fuelType: string;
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
