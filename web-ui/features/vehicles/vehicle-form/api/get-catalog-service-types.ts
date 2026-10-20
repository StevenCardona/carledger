import { apiAgent } from "@/lib/api/api-agent";
import type { ICatalogServiceType } from "@/features/vehicles/vehicle-form/types/catalog";

export function getCatalogServiceTypes(): Promise<ICatalogServiceType[]> {
  return apiAgent.get<ICatalogServiceType[]>("/api/v1/catalog/service-types");
}
