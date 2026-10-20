"use client";

import {
  useState,
  type JSX,
  type ReactNode,
} from "react";
import { useAuth } from "@clerk/nextjs";
import { QueryClientProvider } from "@tanstack/react-query";

import { apiAgent } from "@/lib/api/api-agent";
import { createQueryClient } from "@/lib/api/query-client";

interface IApiProviderProps {
  children: ReactNode;
}

/**
 * Wires Clerk session tokens into apiAgent and provides TanStack Query.
 * Registers the token getter during render (before child queries fire).
 * Does not clear the getter on unmount — React Strict Mode would race
 * in-flight requests; signed-out render clears it instead.
 */
export function ApiProvider({ children }: IApiProviderProps): JSX.Element {
  const { getToken, isLoaded, isSignedIn } = useAuth();
  const [queryClient] = useState(() => createQueryClient());

  // Attach before child effects / TanStack Query run in the same commit.
  if (isLoaded && isSignedIn) {
    apiAgent.setAuthTokenGetter(() => getToken());
  } else if (isLoaded && !isSignedIn) {
    apiAgent.setAuthTokenGetter(null);
  }

  return (
    <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
  );
}
