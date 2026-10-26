import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateMemberInvitationBody,
  ICreateMemberInvitationResult,
} from "@/features/vehicles/shared/types/vehicle-member";

/**
 * POST /api/v1/vehicles/{id}/members/invitations
 */
export function createMemberInvitation(
  vehicleId: string,
  body: ICreateMemberInvitationBody,
): Promise<ICreateMemberInvitationResult> {
  return apiAgent.post<ICreateMemberInvitationResult>(
    `/api/v1/vehicles/${vehicleId}/members/invitations`,
    body,
  );
}
