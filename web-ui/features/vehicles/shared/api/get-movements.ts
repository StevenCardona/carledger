import { apiAgent } from "@/lib/api/api-agent";
import type { IMovementsPage } from "@/features/vehicles/shared/types/movement";

export interface IGetMovementsParams {
  vehicleId?: string | null;
  from?: string | null;
  to?: string | null;
  type?: "all" | "expense" | "fuel" | "income" | string;
  limit?: number;
  cursor?: string | null;
}

/**
 * Unified movement feed from GET /api/v1/movements.
 */
export function getMovements(
  params: IGetMovementsParams = {},
): Promise<IMovementsPage> {
  const search = new URLSearchParams();
  if (params.vehicleId) {
    search.set("vehicleId", params.vehicleId);
  }
  if (params.from) {
    search.set("from", params.from);
  }
  if (params.to) {
    search.set("to", params.to);
  }
  if (params.type) {
    search.set("type", params.type);
  }
  if (params.limit != null) {
    search.set("limit", String(params.limit));
  }
  if (params.cursor) {
    search.set("cursor", params.cursor);
  }
  const query = search.toString();
  return apiAgent.get<IMovementsPage>(
    `/api/v1/movements${query ? `?${query}` : ""}`,
  );
}
