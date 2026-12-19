import { apiAgent } from "@/lib/api/api-agent";

export interface IDismissProfileCardResult {
  vehicleId: string;
  profileCardDismissedAt: string;
}

/**
 * POST /vehicles/{id}/profile-card/dismiss — "Ahora no" on Completa tu ficha.
 */
export function dismissProfileCard(
  vehicleId: string,
): Promise<IDismissProfileCardResult> {
  return apiAgent.post<IDismissProfileCardResult>(
    `/api/v1/vehicles/${vehicleId}/profile-card/dismiss`,
    {},
  );
}
