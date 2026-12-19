import type { LucideIcon } from "lucide-react";

import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import type { StatusBadgeTone } from "@/shared/components/status-badge";

export type VehicleDetailSectionId =
  | "resumen"
  | "historial"
  | "pendientes"
  | "ficha";

export type VehicleDetailEventFilter =
  | "all"
  | "expense"
  | "fuel"
  | "income";

export interface IVehicleDetailHeader {
  id: string;
  displayName: string;
  plate: string;
  modelYear: number;
  currentOdometer: number;
  fuelTypeLabel: string;
  activityLabel: string;
  use: string;
  color: string | null;
  statusLabel: string;
  statusTone: StatusBadgeTone;
  verified: boolean;
  photoUrl: string | null;
  profileCardDismissedAt: string | null;
}

export interface IVehicleDetailMetrics {
  displayMode: "personal" | "withIncome" | "work" | string;
  monthExpense: number;
  monthExpenseTrendLabel: string;
  monthIncome: number;
  monthIncomeTrendLabel: string;
  monthResult: number | null;
  resultKind: "profit" | "netCost" | string | null;
  monthResultTrendLabel: string;
  costPerKm: number | null;
  kmDriven: number;
  consumptionKmPerGallon: number | null;
  currency: string;
}

export interface IVehicleDetailEvent {
  id: string;
  filter: Exclude<VehicleDetailEventFilter, "all">;
  title: string;
  subtitle: string;
  categoryLabel: string;
  categoryTone: StatusBadgeTone;
  amount: number;
  currency: string;
  dateLabel: string;
  icon: LucideIcon;
  attachmentId: string | null;
}

export interface IServiceProgress {
  label: string;
  remainingKm: number;
  progressPercent: number;
}

export interface IRegulatoryStatusRow {
  id: string;
  label: string;
  statusLabel: string;
  tone: StatusBadgeTone;
}

export interface IVehicleApiActivity {
  id: string;
  vehicleId: string;
  activityType: string;
  platformOrClient: string | null;
  startedOn: string;
  endedOn: string | null;
}

export interface IVehicleApiDetail {
  id: string;
  trimId: string | null;
  makeId: string | null;
  modelId: string | null;
  vehicleClassId: string;
  serviceTypeId: string;
  plate: string;
  displayName: string;
  makeName: string;
  modelName: string;
  trimName: string | null;
  customMake?: string | null;
  customModel?: string | null;
  vin: string | null;
  engineNumber: string | null;
  chassisNumber: string | null;
  modelYear: number;
  color: string | null;
  displacementCc: number | null;
  fuelType: string | null;
  capacity: number | null;
  registrationCityId: string | null;
  registrationDate: string | null;
  currentOdometer: number;
  purchaseDate: string | null;
  purchasePriceAmount: number | null;
  purchasePriceCurrency: string | null;
  status: string;
  verificationStatus: string;
  photoUrl: string | null;
  profileCardDismissedAt?: string | null;
  use?: string;
  currentActivity: IVehicleApiActivity | null;
  nextPending?: IPendingItemApiItem | null;
  monthSummary?: {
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
    resultKind?: string | null;
  } | null;
}
