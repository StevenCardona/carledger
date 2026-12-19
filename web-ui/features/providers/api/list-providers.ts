import { apiAgent } from "@/lib/api/api-agent";
import type { IProviderApiItem } from "@/features/providers/types/provider";

export interface IListProvidersParams {
  type?: string;
  q?: string;
  cityId?: string | null;
}

/**
 * GET /api/v1/providers — up to 8 suggestions.
 */
export function listProviders(
  params: IListProvidersParams = {},
): Promise<IProviderApiItem[]> {
  return apiAgent.get<IProviderApiItem[]>("/api/v1/providers", {
    params: {
      type: params.type,
      q: params.q || undefined,
      cityId: params.cityId || undefined,
    },
  });
}
