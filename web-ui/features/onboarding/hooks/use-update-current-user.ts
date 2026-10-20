"use client";

import {
  useMutation,
  useQueryClient,
  type UseMutationResult,
} from "@tanstack/react-query";

import { updateCurrentUser } from "@/features/onboarding/api/update-current-user";
import { CURRENT_USER_QUERY_KEY } from "@/features/onboarding/constants/query-keys";
import type {
  IUpdateCurrentUserBody,
  IUserProfile,
} from "@/features/onboarding/types/user-profile";

/**
 * Persists onboarding fields and refreshes the current-user query.
 */
export function useUpdateCurrentUser(): UseMutationResult<
  IUserProfile,
  Error,
  IUpdateCurrentUserBody
> {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (body) => updateCurrentUser(body),
    onSuccess: (profile) => {
      queryClient.setQueryData(CURRENT_USER_QUERY_KEY, profile);
    },
  });
}
