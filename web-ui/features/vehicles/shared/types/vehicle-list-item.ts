import {
  ACTIVITY_TYPE_OPTIONS,
  fuelTypeLabel,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import { myRoleListBadge } from "@/features/vehicles/shared/types/vehicle-member";
import {
  activityTypeLabel,
  vehicleUseLabel,
} from "@/shared/lib/glossary-labels";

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
  use?: string;
  currentActivity: {
    id: string;
    vehicleId: string;
    activityType: string;
    platformOrClient: string | null;
    startedOn: string;
    endedOn: string | null;
  } | null;
  upcomingPendingCount?: number;
  /** @deprecated Prefer upcomingPendingCount */
  upcomingReminderCount?: number;
  nextPending?: IPendingItemApiItem | null;
  photoUrl: string | null;
  /** Access role for the current user (B-01). */
  myRole?: string | null;
  monthSummary: {
    from: string;
    to: string;
    totalExpenses: number;
    totalIncomes: number;
    profit: number;
    currency: string;
    costPerKm: number | null;
    expenses?: number;
    incomes?: number;
    result?: number | null;
    resultKind?: "profit" | "netCost" | string | null;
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
  use: "personal" | "work" | string;
  useLabel: string;
  statusLabel: string;
  statusTone: VehicleReminderTone;
  currentOdometer: number;
  monthExpense: number;
  monthIncome: number;
  monthProfit: number;
  monthResult: number | null;
  resultKind: "profit" | "netCost" | string | null;
  currency: string;
  upcomingPendingCount: number;
  nextPending: IPendingItemApiItem | null;
  photoUrl: string | null;
  myRole: string | null;
  roleBadge: string | null;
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

function resolveUse(
  item: IVehicleApiListItem,
): "personal" | "work" | string {
  if (item.use === "work" || item.use === "personal") {
    return item.use;
  }
  const activity = item.currentActivity?.activityType;
  if (activity && activity !== "personal") {
    return "work";
  }
  return "personal";
}

export function mapApiVehicleToListItem(
  item: IVehicleApiListItem,
): IVehicleListItem {
  const summary = item.monthSummary;
  const active = item.status === "active";
  const use = resolveUse(item);
  const activityType = item.currentActivity?.activityType;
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
    activityLabel:
      ACTIVITY_TYPE_OPTIONS.find((option) => option.value === activityType)
        ?.label ?? activityTypeLabel(activityType),
    use,
    useLabel: vehicleUseLabel(use),
    statusLabel: active ? "Activo" : item.status,
    statusTone: active ? "success" : "info",
    currentOdometer: item.currentOdometer,
    monthExpense: summary?.expenses ?? summary?.totalExpenses ?? 0,
    monthIncome: summary?.incomes ?? summary?.totalIncomes ?? 0,
    monthProfit: summary?.profit ?? 0,
    monthResult:
      summary?.result !== undefined
        ? summary.result
        : summary?.profit ?? null,
    resultKind: summary?.resultKind ?? (use === "work" ? "profit" : null),
    currency: summary?.currency ?? "COP",
    upcomingPendingCount:
      item.upcomingPendingCount ?? item.upcomingReminderCount ?? 0,
    nextPending: item.nextPending ?? null,
    photoUrl: item.photoUrl ?? null,
    myRole: item.myRole ?? null,
    roleBadge: myRoleListBadge(item.myRole),
  };
}
