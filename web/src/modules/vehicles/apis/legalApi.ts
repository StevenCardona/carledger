import { httpClient } from '@/shared/api/httpClient'
import type { Obligation, ObligationPayment, TodayRestriction } from '../models/obligation'
import type { ObligationType } from '../models/vehicleSummary'

/** The legal documents that apply to the vehicle, in a fixed order. */
export async function getObligations(vehicleId: string, signal?: AbortSignal): Promise<Obligation[]> {
  const obligations = await httpClient.get<Obligation[]>(`/vehicles/${vehicleId}/obligations`, { signal })
  return obligations
}

/** Records a payment; the API creates its expense and moves the next due date. */
export async function recordObligationPayment(
  vehicleId: string,
  type: ObligationType,
  payment: ObligationPayment,
): Promise<Obligation> {
  const obligation = await httpClient.post<Obligation>(`/vehicles/${vehicleId}/obligations/${type}/payment`, payment)
  return obligation
}

export async function getTodayRestriction(vehicleId: string, signal?: AbortSignal): Promise<TodayRestriction> {
  const restriction = await httpClient.get<TodayRestriction>(`/vehicles/${vehicleId}/restrictions/today`, { signal })
  return restriction
}
