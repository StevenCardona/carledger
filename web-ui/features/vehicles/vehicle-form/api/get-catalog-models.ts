import { apiAgent } from "@/lib/api/api-agent";
import type { ICatalogModel } from "@/features/vehicles/vehicle-form/types/catalog";

export function getCatalogModels(makeId: string): Promise<ICatalogModel[]> {
  return apiAgent.get<ICatalogModel[]>("/api/v1/catalog/models", {
    params: { makeId },
  });
}
