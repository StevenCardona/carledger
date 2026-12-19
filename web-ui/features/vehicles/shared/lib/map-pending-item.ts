import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import { formatIsoDateEsCO, formatKm } from "@/shared/lib/format-es-co";
import { urgencyLabel } from "@/shared/lib/glossary-labels";

export type PendingUrgencyTone = "ok" | "due_soon" | "overdue";

export interface IPendingRow {
  id: string;
  vehicleId: string;
  title: string;
  vehicleLabel: string;
  dueLabel: string;
  statusLabel: string;
  urgency: PendingUrgencyTone;
  estimatedAmount: number | null;
  conceptCode: string;
}

function normalizeUrgency(raw: string): PendingUrgencyTone {
  if (raw === "overdue" || raw === "due_soon" || raw === "ok") {
    return raw;
  }
  return "ok";
}

function formatDueLabel(item: IPendingItemApiItem): string {
  const parts: string[] = [];
  if (item.dueDate) {
    const dateLabel = formatIsoDateEsCO(item.dueDate);
    if (item.remainingDays != null) {
      if (item.remainingDays < 0) {
        parts.push(
          `Vencido hace ${Math.abs(item.remainingDays)} días`,
        );
      } else {
        parts.push(`Vence el ${dateLabel} · en ${item.remainingDays} días`);
      }
    } else {
      parts.push(`Vence el ${dateLabel}`);
    }
  }
  if (item.dueOdometerKm != null) {
    if (item.remainingKm != null) {
      if (item.remainingKm < 0) {
        parts.push(`Pasó por ${formatKm(Math.abs(item.remainingKm))}`);
      } else {
        parts.push(`Faltan ${formatKm(item.remainingKm)}`);
      }
    } else {
      parts.push(`A los ${formatKm(item.dueOdometerKm)}`);
    }
  }
  return parts.join(" · ") || "Sin fecha";
}

/**
 * Maps API pending item to a UI row.
 */
export function mapPendingItemToRow(item: IPendingItemApiItem): IPendingRow {
  return {
    id: item.id,
    vehicleId: item.vehicleId,
    title: item.displayTitle || item.conceptLabel,
    vehicleLabel: `${item.vehicleName} · ${item.vehiclePlate}`,
    dueLabel: formatDueLabel(item),
    statusLabel: urgencyLabel(item.urgency),
    urgency: normalizeUrgency(item.urgency),
    estimatedAmount: item.estimatedAmount,
    conceptCode: item.conceptCode,
  };
}

/**
 * Short chip label for vehicle list (VL-01).
 */
export function formatNextPendingChip(
  item: IPendingItemApiItem | null | undefined,
): string | null {
  if (!item) {
    return null;
  }
  const title = item.displayTitle || item.conceptLabel;
  if (item.remainingKm != null) {
    if (item.remainingKm < 0) {
      return `${title} · vencido`;
    }
    return `${title} · faltan ${formatKm(item.remainingKm)}`;
  }
  if (item.remainingDays != null) {
    if (item.remainingDays < 0) {
      return `${title} · vencido`;
    }
    return `${title} · en ${item.remainingDays} días`;
  }
  return title;
}
