"use client";

import {
  useQuery,
  type UseQueryResult,
} from "@tanstack/react-query";
import { useAuth } from "@clerk/nextjs";

import { getCurrentUser } from "@/features/onboarding/api/get-current-user";
import { CURRENT_USER_QUERY_KEY } from "@/features/onboarding/constants/query-keys";
import type { IUserProfile } from "@/features/onboarding/types/user-profile";

/**
 * Fetches the domain profile (JIT on first call).
 * Waits for a Clerk session so the Bearer token is already attached.
 */
export function useCurrentUser(): UseQueryResult<IUserProfile, Error> {
  const { isLoaded, isSignedIn } = useAuth();

  return useQuery({
    queryKey: CURRENT_USER_QUERY_KEY,
    queryFn: () => getCurrentUser(),
    enabled: isLoaded && Boolean(isSignedIn),
    retry: 1,
  });
}
