/** Opens the add-expense dialog on the vehicle detail route. */
export const VEHICLE_ACTION_ADD_EXPENSE = "add-expense" as const;

/** Opens the add-fuel dialog on the vehicle detail route. */
export const VEHICLE_ACTION_ADD_FUEL = "add-fuel" as const;

/** Opens the add-income dialog on the vehicle detail route. */
export const VEHICLE_ACTION_ADD_INCOME = "add-income" as const;

export const VEHICLE_ACTIONS = [
  VEHICLE_ACTION_ADD_EXPENSE,
  VEHICLE_ACTION_ADD_FUEL,
  VEHICLE_ACTION_ADD_INCOME,
] as const;

export type VehicleAction = (typeof VEHICLE_ACTIONS)[number];

export const VEHICLE_ACTION_QUERY_KEY = "action" as const;

/**
 * Builds a detail href with an optional vehicle action query param.
 * Safe for server and client modules (no nuqs).
 */
export function vehicleDetailHref(
  vehicleId: string,
  action?: VehicleAction | null,
): string {
  const base = `/vehicles/${vehicleId}`;
  if (!action) {
    return base;
  }
  return `${base}?${VEHICLE_ACTION_QUERY_KEY}=${action}`;
}
