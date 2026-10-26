/** One row from GET /api/v1/movements. */
export interface IMovementApiItem {
  id: string;
  kind: "expense" | "fuel" | "income" | string;
  date: string;
  title: string;
  conceptCode: string | null;
  categoryCode: string | null;
  amount: number;
  signedAmount: number;
  odometerKm: number | null;
  vehicleId: string;
  vehicleName: string;
  plate: string;
  hasAttachment: boolean;
  expenseId: string | null;
}

export interface IMovementsPage {
  items: readonly IMovementApiItem[];
  nextCursor: string | null;
}
