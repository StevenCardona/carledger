import { apiAgent } from "@/lib/api/api-agent";
import type { IUserProfile } from "@/features/onboarding/types/user-profile";

/**
 * Loads (or JIT-creates) the domain profile for the Clerk session.
 */
export function getCurrentUser(): Promise<IUserProfile> {
  return apiAgent.get<IUserProfile>("/api/v1/users/me");
}
