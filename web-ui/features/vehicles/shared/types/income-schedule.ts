/** Income schedule from GET/POST /vehicles/{id}/income-schedules (B-07). */
export interface IIncomeScheduleApiItem {
  id: string;
  vehicleId: string;
  amount: number;
  currency: string;
  description: string | null;
  frequency: string;
  includeSundays: boolean;
  startsOn: string;
  endsOn: string | null;
  lastGeneratedOn: string | null;
  status: string;
}

export interface ICreateIncomeScheduleBody {
  amount: number;
  currency?: string;
  description?: string | null;
  frequency: string;
  includeSundays?: boolean | null;
  startsOn: string;
  endsOn?: string | null;
}

export interface IUpdateIncomeScheduleBody {
  amount: number;
  currency?: string;
  description?: string | null;
  frequency: string;
  includeSundays?: boolean | null;
  startsOn: string;
  endsOn?: string | null;
  status?: string | null;
}

export const INCOME_SCHEDULE_FREQUENCY_OPTIONS = [
  { id: "daily", label: "Cada día" },
  { id: "weekly", label: "Cada semana" },
  { id: "monthly", label: "Cada mes" },
] as const;

/**
 * Spanish label for schedule frequency.
 */
export function incomeScheduleFrequencyLabel(
  code: string | null | undefined,
): string {
  if (!code) {
    return "";
  }
  return (
    INCOME_SCHEDULE_FREQUENCY_OPTIONS.find((o) => o.id === code)?.label ?? code
  );
}
