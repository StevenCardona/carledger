import { apiAgent } from "@/lib/api/api-agent";
import type { IDashboardApi } from "@/features/home/types/dashboard";

export interface IGetDashboardParams {
  vehicleId?: string | null;
  period?: "month" | "year" | string;
  year?: number;
  month?: number;
}

/**
 * Loads Home KPIs from GET /api/v1/dashboard.
 */
export function getDashboard(
  params: IGetDashboardParams = {},
): Promise<IDashboardApi> {
  const search = new URLSearchParams();
  if (params.vehicleId) {
    search.set("vehicleId", params.vehicleId);
  }
  if (params.period) {
    search.set("period", params.period);
  }
  if (params.year != null) {
    search.set("year", String(params.year));
  }
  if (params.month != null) {
    search.set("month", String(params.month));
  }
  const query = search.toString();
  return apiAgent.get<IDashboardApi>(
    `/api/v1/dashboard${query ? `?${query}` : ""}`,
  );
}
