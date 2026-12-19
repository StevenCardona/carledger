export interface IVehicleExpenseMaintenanceLine {
  itemType: string;
  description: string;
  quantity: number;
  unitPrice: number;
  currency: string;
}

export interface IVehicleExpenseMaintenance {
  type: string;
  notes: string | null;
  items: readonly IVehicleExpenseMaintenanceLine[];
}

export interface IVehicleExpenseApiItem {
  id: string;
  vehicleId: string;
  categoryId: string;
  conceptCode?: string | null;
  categoryCode: string;
  categoryName: string;
  amount: number;
  currency: string;
  date: string;
  odometer: number;
  description: string | null;
  providerName: string | null;
  paymentMethod: string | null;
  attachmentId: string | null;
  maintenance: IVehicleExpenseMaintenance | null;
}
