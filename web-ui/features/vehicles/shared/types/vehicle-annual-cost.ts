/** GET /vehicles/{id}/annual-cost (B-08). */
export interface IAnnualCostBreakdownItem {
  code: string;
  label: string;
  annual: number;
  source: string;
}

export interface IVehicleAnnualCostApi {
  annualEstimate: number;
  monthlyReserve: number;
  currency: string;
  breakdown: IAnnualCostBreakdownItem[];
}
