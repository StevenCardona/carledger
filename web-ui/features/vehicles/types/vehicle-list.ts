import type { VehicleClassGroup } from "@/features/vehicles/types/vehicle-list-item";

export type VehicleListPreviewMode = "data" | "empty" | "error";

export type VehicleListSortValue = "profit_desc" | "profit_asc";

export const VEHICLE_FILTER_ALL = "all" as const;
export const VEHICLE_FILTER_CAR = "car" as const;
export const VEHICLE_FILTER_MOTO = "moto" as const;
export const VEHICLE_FILTER_TRUCK = "truck" as const;

export type VehicleListFilterId =
  | typeof VEHICLE_FILTER_ALL
  | VehicleClassGroup;

/**
 * Maps `?preview=` query values to list preview modes.
 */
export function resolveVehicleListPreview(
  raw: string | null,
): VehicleListPreviewMode {
  if (raw === "empty" || raw === "error") {
    return raw;
  }
  return "data";
}
