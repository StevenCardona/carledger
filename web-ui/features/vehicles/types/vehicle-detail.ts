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

export interface IVehicleApiDetail {
  id: string;
  plate: string;
  displayName: string;
  makeName: string;
  modelName: string;
  trimName: string | null;
  modelYear: number;
  currentOdometer: number;
  fuelType: string | null;
  status: string;
  verificationStatus: string;
}
