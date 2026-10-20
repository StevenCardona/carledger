import type { QueryClient } from "@tanstack/react-query";

import {
  VEHICLE_ATTACHMENTS_QUERY_KEY,
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_EXPENSES_QUERY_KEY,
  VEHICLE_FUEL_LOGS_QUERY_KEY,
  VEHICLE_INCOMES_QUERY_KEY,
  VEHICLE_SUMMARY_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";

export type VehicleQueryKey =
  | typeof VEHICLES_QUERY_KEY
  | typeof VEHICLE_DETAIL_QUERY_KEY
  | typeof VEHICLE_EXPENSES_QUERY_KEY
  | typeof VEHICLE_INCOMES_QUERY_KEY
  | typeof VEHICLE_SUMMARY_QUERY_KEY
  | typeof VEHICLE_FUEL_LOGS_QUERY_KEY
  | typeof VEHICLE_ATTACHMENTS_QUERY_KEY
  | readonly unknown[];

const DEFAULT_KEYS: readonly VehicleQueryKey[] = [
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_EXPENSES_QUERY_KEY,
  VEHICLE_INCOMES_QUERY_KEY,
  VEHICLE_FUEL_LOGS_QUERY_KEY,
  VEHICLE_SUMMARY_QUERY_KEY,
  VEHICLES_QUERY_KEY,
];

/**
 * Invalidates the common vehicle domain query keys after a mutation.
 */
export async function invalidateVehicleQueries(
  queryClient: QueryClient,
  extras: readonly VehicleQueryKey[] = [],
): Promise<void> {
  const keys = [...DEFAULT_KEYS, ...extras];
  await Promise.all(
    keys.map((queryKey) => queryClient.invalidateQueries({ queryKey })),
  );
}
