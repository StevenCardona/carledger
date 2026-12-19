export interface IDashboardPeriod {
  type: string;
  year: number;
  month: number | null;
  from: string;
  to: string;
}

export interface IDashboardComparison {
  available: boolean;
  previousLabel: string | null;
  expensesDelta?: number | null;
  incomesDelta?: number | null;
  resultDelta?: number | null;
}

export interface IDashboardTotals {
  expenses: number;
  incomes: number;
  result: number | null;
  resultKind: "profit" | "netCost" | string | null;
  kmTotal: number;
  costPerKm: number | null;
  monthlyAverage: number | null;
  comparison: IDashboardComparison;
}

export interface IDashboardVehicleRow {
  vehicleId: string;
  name: string;
  plate: string;
  use: string;
  expenses: number;
  incomes: number;
  result: number | null;
  resultKind: "profit" | "netCost" | string | null;
  km: number;
  costPerKm: number | null;
  kmPerGallon: number | null;
  kmPerGallonSuspect: boolean;
}

export interface IDashboardCategory {
  code: string;
  label: string;
  amount: number;
  percent: number;
}

export interface IDashboardMonth {
  month: number;
  fuel: number;
  maintenance: number;
  documents: number;
  other: number;
}

/** Response body of GET /api/v1/dashboard. */
export interface IDashboardApi {
  period: IDashboardPeriod;
  displayMode: "personal" | "withIncome" | "work" | string;
  totals: IDashboardTotals;
  vehicles: readonly IDashboardVehicleRow[];
  categories: readonly IDashboardCategory[];
  monthly: readonly IDashboardMonth[];
}
