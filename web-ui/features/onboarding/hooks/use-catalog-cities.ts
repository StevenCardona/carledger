"use client";

import {
  useQuery,
  type UseQueryResult,
} from "@tanstack/react-query";
import { useAuth } from "@clerk/nextjs";

import { getCatalogCities } from "@/features/onboarding/api/get-catalog-cities";
import { CATALOG_CITIES_QUERY_KEY } from "@/features/onboarding/constants/query-keys";
import type { ICatalogCity } from "@/features/onboarding/types/catalog-city";

/**
 * Loads catalog cities for onboarding. Waits for a Clerk session for Bearer auth.
 */
export function useCatalogCities(): UseQueryResult<ICatalogCity[], Error> {
  const { isLoaded, isSignedIn } = useAuth();

  return useQuery({
    queryKey: CATALOG_CITIES_QUERY_KEY,
    queryFn: () => getCatalogCities(),
    enabled: isLoaded && Boolean(isSignedIn),
    retry: 1,
    staleTime: 60 * 60 * 1000,
  });
}
