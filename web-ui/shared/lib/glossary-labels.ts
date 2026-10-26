/**
 * Spanish UI labels for internal API codes (design §6.2 / UX-10).
 * Never render raw codes like `daily`, `oil_change`, `fuel` in the UI.
 */

const INCOME_PERIOD_LABELS: Record<string, string> = {
  daily: "Diario",
  weekly: "Semanal",
  monthly: "Mensual",
  contract: "Contrato",
};

const CATEGORY_CODE_LABELS: Record<string, string> = {
  fuel: "Combustible",
  maintenance: "Mantenimiento",
  documents: "Documentos e impuestos",
  other: "Otros",
};

const CONCEPT_CODE_LABELS: Record<string, string> = {
  oil_change: "Cambio de aceite",
  maintenance_general: "Mantenimiento o reparación",
  soat: "SOAT",
  tecnomecanica: "Tecnomecánica",
  vehicle_tax: "Impuesto vehicular",
  insurance: "Seguro",
  other: "Otro gasto",
};

const ACTIVITY_TYPE_LABELS: Record<string, string> = {
  personal: "Personal",
  taxi: "Taxi",
  platform: "Plataforma",
  contract: "Contrato",
  cargo: "Carga",
  other: "Otro",
};

const URGENCY_LABELS: Record<string, string> = {
  ok: "Al día",
  due_soon: "Por vencer",
  overdue: "Vencido",
};

/**
 * Label for an income period code, or empty when unset.
 */
export function incomePeriodLabel(code: string | null | undefined): string {
  if (!code) {
    return "";
  }
  return INCOME_PERIOD_LABELS[code] ?? code;
}

/**
 * Label for an expense category code.
 */
export function categoryCodeLabel(code: string | null | undefined): string {
  if (!code) {
    return "";
  }
  return CATEGORY_CODE_LABELS[code] ?? code;
}

/**
 * Label for an expense concept code (fallback when catalog is unavailable).
 */
export function conceptCodeLabel(code: string | null | undefined): string {
  if (!code) {
    return "";
  }
  return CONCEPT_CODE_LABELS[code] ?? code;
}

/**
 * Label for vehicle activity / use type.
 */
export function activityTypeLabel(code: string | null | undefined): string {
  if (!code) {
    return "Sin uso";
  }
  return ACTIVITY_TYPE_LABELS[code] ?? code;
}

/**
 * Urgency chip label for pending items.
 */
export function urgencyLabel(code: string | null | undefined): string {
  if (!code) {
    return "";
  }
  return URGENCY_LABELS[code] ?? code;
}

/**
 * Result KPI title: Ganancia / Pérdida / Costo neto / empty.
 */
export function resultKindLabel(
  resultKind: string | null | undefined,
  result: number | null | undefined,
): string {
  if (resultKind === "profit") {
    if (result != null && result < 0) {
      return "Pérdida";
    }
    return "Ganancia";
  }
  if (resultKind === "netCost") {
    return "Costo neto";
  }
  return "";
}

/**
 * Vehicle use chip: Personal or Trabajo.
 */
export function vehicleUseLabel(use: string | null | undefined): string {
  if (use === "work") {
    return "Trabajo";
  }
  return "Personal";
}
