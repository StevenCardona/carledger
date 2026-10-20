import { apiAgent } from "@/lib/api/api-agent";
import type { ICatalogVehicleClass } from "@/features/vehicles/vehicle-form/types/catalog";

export function getCatalogVehicleClasses(): Promise<ICatalogVehicleClass[]> {
  return apiAgent.get<ICatalogVehicleClass[]>("/api/v1/catalog/vehicle-classes");
}
