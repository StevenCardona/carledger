import { apiAgent } from "@/lib/api/api-agent";
import type {
  IUpdateCurrentUserBody,
  IUserProfile,
} from "@/features/onboarding/types/user-profile";

/**
 * Saves onboarding fields (city, phone, consent) to the domain profile.
 */
export function updateCurrentUser(
  body: IUpdateCurrentUserBody,
): Promise<IUserProfile> {
  return apiAgent.put<IUserProfile>("/api/v1/users/me", body);
}
