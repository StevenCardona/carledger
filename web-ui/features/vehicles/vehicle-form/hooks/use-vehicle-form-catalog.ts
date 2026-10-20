"use client";

import { useAuth } from "@clerk/nextjs";
import { useQuery } from "@tanstack/react-query";

import { getCatalogMakes } from "@/features/vehicles/vehicle-form/api/get-catalog-makes";
import { getCatalogModels } from "@/features/vehicles/vehicle-form/api/get-catalog-models";
import { getCatalogServiceTypes } from "@/features/vehicles/vehicle-form/api/get-catalog-service-types";
import { getCatalogTrims } from "@/features/vehicles/vehicle-form/api/get-catalog-trims";
import { getCatalogVehicleClasses } from "@/features/vehicles/vehicle-form/api/get-catalog-vehicle-classes";
import { getCatalogCities } from "@/features/onboarding/api/get-catalog-cities";

export const VEHICLE_FORM_CATALOG_KEYS = {
  classes: ["catalog", "vehicle-classes"] as const,
  services: ["catalog", "service-types"] as const,
  makes: ["catalog", "makes"] as const,
  models: (makeId: string) => ["catalog", "models", makeId] as const,
  trims: (modelId: string) => ["catalog", "trims", modelId] as const,
  cities: ["catalog", "cities", "vehicle-form"] as const,
};

/**
 * Loads catalog slices needed by the vehicle create/edit wizard.
 */
export function useVehicleFormCatalog(makeId: string, modelId: string) {
  const { isLoaded, isSignedIn } = useAuth();
  const enabled = isLoaded && Boolean(isSignedIn);

  const classesQuery = useQuery({
    queryKey: VEHICLE_FORM_CATALOG_KEYS.classes,
    queryFn: getCatalogVehicleClasses,
    enabled,
    staleTime: 60_000,
  });

  const servicesQuery = useQuery({
    queryKey: VEHICLE_FORM_CATALOG_KEYS.services,
    queryFn: getCatalogServiceTypes,
    enabled,
    staleTime: 60_000,
  });

  const makesQuery = useQuery({
    queryKey: VEHICLE_FORM_CATALOG_KEYS.makes,
    queryFn: getCatalogMakes,
    enabled,
    staleTime: 60_000,
  });

  const modelsQuery = useQuery({
    queryKey: VEHICLE_FORM_CATALOG_KEYS.models(makeId),
    queryFn: () => getCatalogModels(makeId),
    enabled: enabled && Boolean(makeId),
    staleTime: 60_000,
  });

  const trimsQuery = useQuery({
    queryKey: VEHICLE_FORM_CATALOG_KEYS.trims(modelId),
    queryFn: () => getCatalogTrims(modelId),
    enabled: enabled && Boolean(modelId),
    staleTime: 60_000,
  });

  const citiesQuery = useQuery({
    queryKey: VEHICLE_FORM_CATALOG_KEYS.cities,
    queryFn: () => getCatalogCities(),
    enabled,
    staleTime: 60_000,
  });

  return {
    classesQuery,
    servicesQuery,
    makesQuery,
    modelsQuery,
    trimsQuery,
    citiesQuery,
  };
}
