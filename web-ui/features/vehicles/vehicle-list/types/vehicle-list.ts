import type { VehicleClassGroup } from "@/features/vehicles/shared/types/vehicle-list-item";

export type VehicleListSortValue = "profit_desc" | "profit_asc";

export const VEHICLE_FILTER_ALL = "all" as const;
export const VEHICLE_FILTER_CAR = "car" as const;
export const VEHICLE_FILTER_MOTO = "moto" as const;
export const VEHICLE_FILTER_TRUCK = "truck" as const;

export type VehicleListFilterId =
  | typeof VEHICLE_FILTER_ALL
  | VehicleClassGroup;
