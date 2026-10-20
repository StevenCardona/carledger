import { apiAgent } from "@/lib/api/api-agent";
import type { ICatalogMake } from "@/features/vehicles/vehicle-form/types/catalog";

export function getCatalogMakes(): Promise<ICatalogMake[]> {
  return apiAgent.get<ICatalogMake[]>("/api/v1/catalog/makes");
}
