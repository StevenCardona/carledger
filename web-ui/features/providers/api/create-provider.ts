import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateProviderBody,
  IProviderApiItem,
} from "@/features/providers/types/provider";

/**
 * POST /api/v1/providers — creates or returns existing normalized match.
 */
export function createProvider(
  body: ICreateProviderBody,
): Promise<IProviderApiItem> {
  return apiAgent.post<IProviderApiItem>("/api/v1/providers", body);
}
