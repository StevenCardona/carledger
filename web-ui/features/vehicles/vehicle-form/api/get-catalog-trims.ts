import { apiAgent } from "@/lib/api/api-agent";
import type { ICatalogTrim } from "@/features/vehicles/vehicle-form/types/catalog";

export function getCatalogTrims(modelId: string): Promise<ICatalogTrim[]> {
  return apiAgent.get<ICatalogTrim[]>("/api/v1/catalog/trims", {
    params: { modelId },
  });
}
