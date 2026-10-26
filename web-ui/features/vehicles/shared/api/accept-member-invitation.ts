import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleMemberApiItem } from "@/features/vehicles/shared/types/vehicle-member";

/**
 * POST /api/v1/invitations/{token}/accept
 */
export function acceptMemberInvitation(
  token: string,
): Promise<IVehicleMemberApiItem> {
  return apiAgent.post<IVehicleMemberApiItem>(
    `/api/v1/invitations/${encodeURIComponent(token)}/accept`,
  );
}
