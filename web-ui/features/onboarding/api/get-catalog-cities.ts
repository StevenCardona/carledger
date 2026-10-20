import { apiAgent } from "@/lib/api/api-agent";
import type { ICatalogCity } from "@/features/onboarding/types/catalog-city";

/**
 * Lists DIVIPOLA cities (optional name / DANE code filter).
 */
export function getCatalogCities(q?: string): Promise<ICatalogCity[]> {
  return apiAgent.get<ICatalogCity[]>("/api/v1/catalog/cities", {
    params: q ? { q } : undefined,
  });
}
