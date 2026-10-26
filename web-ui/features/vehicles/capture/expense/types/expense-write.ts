export interface ICreateExpenseBody {
  conceptCode: string;
  amount: number;
  currency: "COP";
  date: string;
  odometer?: number | null;
  description?: string | null;
  attachmentId?: string | null;
  providerName?: string | null;
  paymentMethod?: string | null;
}

export interface ICreateExpenseResult {
  id: string;
  vehicleId: string;
  categoryId: string;
  conceptCode: string | null;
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
}
