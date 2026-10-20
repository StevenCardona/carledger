import {
  ACTIVITY_TYPE_OPTIONS,
  fuelTypeLabel,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";

export type VehicleClassGroup = "car" | "moto" | "truck";

export type VehicleReminderTone = "success" | "warning" | "destructive" | "info";

/** Raw item from GET /api/v1/vehicles. */
export interface IVehicleApiListItem {
  id: string;
  plate: string;
  displayName: string;
  modelYear: number;
  makeName: string;
  modelName: string;
  trimName: string | null;
  className: string;
  classGroup: string;
  status: string;
  color: string | null;
  fuelType: string | null;
  currentOdometer: number;
  currentActivity: {
    id: string;
    vehicleId: string;
    activityType: string;
    platformOrClient: string | null;
    startedOn: string;
    endedOn: string | null;
  } | null;
  upcomingReminderCount: number;
  photoUrl: string | null;
  monthSummary: {
    from: string;
    to: string;
    totalExpenses: number;
    totalIncomes: number;
    profit: number;
    currency: string;
    costPerKm: number | null;
  };
}

/**
 * Client-side shape for the vehicles list cards and filters.
 */
export interface IVehicleListItem {
  id: string;
  plate: string;
  displayName: string;
  modelYear: number;
  makeName: string;
  modelName: string;
  trimName: string | null;
  classLabel: string;
  classGroup: VehicleClassGroup;
  color: string | null;
  fuelTypeLabel: string;
  activityLabel: string;
  statusLabel: string;
  statusTone: VehicleReminderTone;
  currentOdometer: number;
  monthExpense: number;
  monthIncome: number;
  monthProfit: number;
  currency: string;
  upcomingReminderCount: number;
  photoUrl: string | null;
}

export function mapClassGroup(raw: string | null | undefined): VehicleClassGroup {
  const normalized = (raw ?? "").toLowerCase();
  if (normalized.includes("moto")) {
    return "moto";
  }
  if (
    normalized.includes("truck") ||
    normalized.includes("cargo") ||
    normalized.includes("heavy") ||
    normalized.includes("camion")
  ) {
    return "truck";
  }
  return "car";
}

function activityLabel(activityType: string | null | undefined): string {
  if (!activityType) {
    return "Sin actividad";
  }
  return (
    ACTIVITY_TYPE_OPTIONS.find((option) => option.value === activityType)
      ?.label ?? activityType
  );
}

export function mapApiVehicleToListItem(
  item: IVehicleApiListItem,
): IVehicleListItem {
  const summary = item.monthSummary;
  const active = item.status === "active";
  return {
    id: item.id,
    plate: item.plate,
    displayName: item.displayName,
    modelYear: item.modelYear,
    makeName: item.makeName,
    modelName: item.modelName,
    trimName: item.trimName,
    classLabel: item.className || "Vehículo",
    classGroup: mapClassGroup(item.classGroup),
    color: item.color,
    fuelTypeLabel: fuelTypeLabel(item.fuelType),
    activityLabel: activityLabel(item.currentActivity?.activityType),
    statusLabel: active ? "Activo" : item.status,
    statusTone: active ? "success" : "info",
    currentOdometer: item.currentOdometer,
    monthExpense: summary?.totalExpenses ?? 0,
    monthIncome: summary?.totalIncomes ?? 0,
    monthProfit: summary?.profit ?? 0,
    currency: summary?.currency ?? "COP",
    upcomingReminderCount: item.upcomingReminderCount ?? 0,
    photoUrl: item.photoUrl ?? null,
  };
}
