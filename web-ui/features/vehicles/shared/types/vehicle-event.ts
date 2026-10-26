/** History event from GET/POST /vehicles/{id}/events (B-06). */
export interface IVehicleEventApiItem {
  id: string;
  vehicleId: string;
  type: string;
  eventDate: string;
  title: string;
  description: string | null;
  odometerKm: number | null;
  expenseId: string | null;
}

export interface ICreateVehicleEventBody {
  type: string;
  eventDate: string;
  title: string;
  description?: string | null;
  odometerKm?: number | null;
  expenseId?: string | null;
}

export const VEHICLE_EVENT_TYPE_OPTIONS = [
  { id: "accident", label: "Choque o accidente" },
  { id: "inspection", label: "Inspección" },
  { id: "modification", label: "Modificación" },
  { id: "major_repair", label: "Reparación mayor" },
  { id: "ownership_change", label: "Cambio de dueño" },
  { id: "other", label: "Otro" },
] as const;

/**
 * Spanish label for a vehicle event type.
 */
export function vehicleEventTypeLabel(code: string | null | undefined): string {
  if (!code) {
    return "";
  }
  return VEHICLE_EVENT_TYPE_OPTIONS.find((o) => o.id === code)?.label ?? code;
}
