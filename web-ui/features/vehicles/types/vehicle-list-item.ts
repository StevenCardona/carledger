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
  currentOdometer: number;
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
  classLabel: string;
  classGroup: VehicleClassGroup;
  activityLabel: string;
  statusLabel: string;
  statusTone: VehicleReminderTone;
  currentOdometer: number;
  consumptionKmPerLiter: number | null;
  monthExpense: number;
  monthIncome: number;
  monthProfit: number;
  currency: string;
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
    classLabel: item.className || "Vehículo",
    classGroup: mapClassGroup(item.classGroup),
    activityLabel: "",
    statusLabel: active ? "Activo" : item.status,
    statusTone: active ? "success" : "info",
    currentOdometer: item.currentOdometer,
    consumptionKmPerLiter: null,
    monthExpense: summary?.totalExpenses ?? 0,
    monthIncome: summary?.totalIncomes ?? 0,
    monthProfit: summary?.profit ?? 0,
    currency: summary?.currency ?? "COP",
  };
}
