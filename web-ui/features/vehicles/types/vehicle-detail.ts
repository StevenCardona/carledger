import type { LucideIcon } from "lucide-react";

import type { ICategoryBarMonth } from "@/shared/components/category-bar-chart";
import type { IReminderRow } from "@/shared/components/reminders-card";
import type { StatusBadgeTone } from "@/shared/components/status-badge";

export type VehicleDetailSectionId =
  | "summary"
  | "expenses"
  | "fuel"
  | "maintenance"
  | "incomes"
  | "documents";

export type VehicleDetailEventFilter =
  | "all"
  | "fuel"
  | "workshop"
  | "documents";

export type VehicleDetailPreview =
  | "default"
  | "sample"
  | "empty"
  | "error"
  | "not_found";

export interface IVehicleDetailHeader {
  id: string;
  displayName: string;
  plate: string;
  modelYear: number;
  currentOdometer: number;
  fuelTypeLabel: string;
  statusLabel: string;
  statusTone: StatusBadgeTone;
  verified: boolean;
}

/** Essential fiche fields shown on the detail summary (no VIN/chassis dump). */
export interface IVehicleDetailFiche {
  plate: string;
  modelYear: number;
  currentOdometer: number;
  fuelTypeLabel: string;
  activityLabel: string;
  color: string | null;
}

export interface IVehicleDetailMetrics {
  monthExpense: number;
  monthExpenseTrendLabel: string;
  monthProfit: number;
  monthProfitTrendLabel: string;
  costPerKm: number | null;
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

export interface IVehicleDetailSample {
  header: IVehicleDetailHeader;
  metrics: IVehicleDetailMetrics;
  sectionCounts: Record<VehicleDetailSectionId, number>;
  chartMonths: readonly ICategoryBarMonth[];
  reminders: readonly IReminderRow[];
  events: readonly IVehicleDetailEvent[];
  serviceProgress: IServiceProgress;
  regulatoryRows: readonly IRegulatoryStatusRow[];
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
  currentActivity: IVehicleApiActivity | null;
  monthSummary?: {
    from: string;
    to: string;
    totalExpenses: number;
    totalIncomes: number;
    profit: number;
    currency: string;
    costPerKm: number | null;
  } | null;
}
