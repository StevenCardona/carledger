export interface IVehicleFuelLogApiItem {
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
  stationProviderId?: string | null;
}
