import {
  Droplets,
  FileText,
  Wrench,
} from "lucide-react";

import type { IVehicleDetailSample } from "@/features/vehicles/types/vehicle-detail";

export const CATEGORY_CHART_LEGEND = [
  { id: "fuel", label: "Combustible", colorClass: "bg-primary" },
  { id: "maintenance", label: "Mantenimiento", colorClass: "bg-warning" },
  { id: "taxes", label: "Impuestos", colorClass: "bg-info" },
  { id: "other", label: "Otros", colorClass: "bg-muted-foreground/40" },
] as const;

/**
 * Sample detail payload for skeleton / preview wiring (summary still sample until spec 10).
 */
export const SAMPLE_VEHICLE_DETAIL: IVehicleDetailSample = {
  header: {
    id: "66666666-6666-6666-6666-666666666001",
    displayName: "Suzuki Swift Dzire",
    plate: "ABC123",
    modelYear: 2023,
    currentOdometer: 48320,
    fuelTypeLabel: "Gasolina corriente",
    activityLabel: "Particular / personal",
    color: "Blanco",
    statusLabel: "Activo",
    statusTone: "success",
    verified: true,
  },
  metrics: {
    monthExpense: 482_750,
    monthExpenseTrendLabel: "↓ 12% vs. mes anterior",
    monthProfit: 1_250_000,
    monthProfitTrendLabel: "↑ 18% vs. mes anterior",
    costPerKm: 385,
    consumptionKmPerGallon: 48.5,
    currency: "COP",
  },
  sectionCounts: {
    summary: 0,
    expenses: 42,
    fuel: 18,
    maintenance: 6,
    incomes: 0,
    documents: 1,
  },
  chartMonths: [
    {
      id: "jan",
      label: "Ene",
      segments: [
        { id: "fuel", label: "Combustible", percent: 52, colorClass: "bg-primary" },
        { id: "maintenance", label: "Mantenimiento", percent: 28, colorClass: "bg-warning" },
        { id: "taxes", label: "Impuestos", percent: 14, colorClass: "bg-info" },
        { id: "other", label: "Otros", percent: 6, colorClass: "bg-muted-foreground/40" },
      ],
    },
    {
      id: "feb",
      label: "Feb",
      segments: [
        { id: "fuel", label: "Combustible", percent: 48, colorClass: "bg-primary" },
        { id: "maintenance", label: "Mantenimiento", percent: 30, colorClass: "bg-warning" },
        { id: "taxes", label: "Impuestos", percent: 12, colorClass: "bg-info" },
        { id: "other", label: "Otros", percent: 10, colorClass: "bg-muted-foreground/40" },
      ],
    },
    {
      id: "mar",
      label: "Mar",
      segments: [
        { id: "fuel", label: "Combustible", percent: 55, colorClass: "bg-primary" },
        { id: "maintenance", label: "Mantenimiento", percent: 25, colorClass: "bg-warning" },
        { id: "taxes", label: "Impuestos", percent: 15, colorClass: "bg-info" },
        { id: "other", label: "Otros", percent: 5, colorClass: "bg-muted-foreground/40" },
      ],
    },
    {
      id: "apr",
      label: "Abr",
      segments: [
        { id: "fuel", label: "Combustible", percent: 50, colorClass: "bg-primary" },
        { id: "maintenance", label: "Mantenimiento", percent: 22, colorClass: "bg-warning" },
        { id: "taxes", label: "Impuestos", percent: 18, colorClass: "bg-info" },
        { id: "other", label: "Otros", percent: 10, colorClass: "bg-muted-foreground/40" },
      ],
    },
    {
      id: "may",
      label: "May",
      segments: [
        { id: "fuel", label: "Combustible", percent: 45, colorClass: "bg-primary" },
        { id: "maintenance", label: "Mantenimiento", percent: 35, colorClass: "bg-warning" },
        { id: "taxes", label: "Impuestos", percent: 12, colorClass: "bg-info" },
        { id: "other", label: "Otros", percent: 8, colorClass: "bg-muted-foreground/40" },
      ],
    },
    {
      id: "jun",
      label: "Jun",
      segments: [
        { id: "fuel", label: "Combustible", percent: 52, colorClass: "bg-primary" },
        { id: "maintenance", label: "Mantenimiento", percent: 28, colorClass: "bg-warning" },
        { id: "taxes", label: "Impuestos", percent: 14, colorClass: "bg-info" },
        { id: "other", label: "Otros", percent: 6, colorClass: "bg-muted-foreground/40" },
      ],
    },
  ],
  reminders: [
    {
      id: "soat",
      title: "SOAT",
      dueLabel: "Vence el 21 nov 2026",
      statusLabel: "En 32 días",
      urgency: "soon",
      actionLabel: "Renovar",
      actionHref: "#",
    },
    {
      id: "tecno",
      title: "Tecnomecánica",
      dueLabel: "Vence el 6 ene 2027",
      statusLabel: "En 78 días",
      urgency: "ok",
      actionLabel: "Agendar",
      actionHref: "#",
    },
    {
      id: "tax",
      title: "Impuesto vehicular",
      dueLabel: "Periodo actual",
      statusLabel: "Al día",
      urgency: "ok",
    },
  ],
  events: [
    {
      id: "e1",
      filter: "fuel",
      title: "Tanqueo de gasolina extra",
      subtitle: "EDS Terpel · 47.800 km",
      categoryLabel: "Combustible",
      categoryTone: "info",
      amount: 120_000,
      currency: "COP",
      dateLabel: "12 jun 2025",
      icon: Droplets,
    },
    {
      id: "e2",
      filter: "workshop",
      title: "Pastillas de frenos y líquido DOT 4",
      subtitle: "Taller Automotriz Norte · 47.200 km",
      categoryLabel: "Mantenimiento",
      categoryTone: "warning",
      amount: 285_000,
      currency: "COP",
      dateLabel: "2 jun 2025",
      icon: Wrench,
    },
    {
      id: "e3",
      filter: "documents",
      title: "Renovación SOAT",
      subtitle: "Seguros Bolívar",
      categoryLabel: "Seguros",
      categoryTone: "success",
      amount: 480_000,
      currency: "COP",
      dateLabel: "20 may 2025",
      icon: FileText,
    },
  ],
  serviceProgress: {
    label: "Cambio de aceite",
    remainingKm: 1680,
    progressPercent: 72,
  },
  regulatoryRows: [
    {
      id: "soat-row",
      label: "SOAT",
      statusLabel: "Vigente",
      tone: "success",
    },
    {
      id: "tecno-row",
      label: "Tecnomecánica",
      statusLabel: "Vigente",
      tone: "success",
    },
    {
      id: "tax-row",
      label: "Impuesto",
      statusLabel: "Al día",
      tone: "success",
    },
  ],
};

export const EMPTY_VEHICLE_DETAIL: IVehicleDetailSample = {
  ...SAMPLE_VEHICLE_DETAIL,
  metrics: {
    monthExpense: 0,
    monthExpenseTrendLabel: "Sin datos del mes",
    monthProfit: 0,
    monthProfitTrendLabel: "Sin datos del mes",
    costPerKm: null,
    consumptionKmPerGallon: null,
    currency: "COP",
  },
  sectionCounts: {
    summary: 0,
    expenses: 0,
    fuel: 0,
    maintenance: 0,
    incomes: 0,
    documents: 0,
  },
  chartMonths: [],
  reminders: [],
  events: [],
  serviceProgress: {
    label: "Próximo servicio",
    remainingKm: 0,
    progressPercent: 0,
  },
  regulatoryRows: [],
};
