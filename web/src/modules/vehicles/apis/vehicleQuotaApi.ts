import { httpClient } from '@/shared/api/httpClient'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { NewFixedQuota } from '../models/newFixedQuota'

/** The vehicle's fixed quotas, newest first. */
export async function getVehicleQuotas(vehicleId: string, signal?: AbortSignal): Promise<FixedQuota[]> {
  const quotas = await httpClient.get<FixedQuota[]>(`/vehicles/${vehicleId}/fixed-quotas`, { signal })
  return quotas
}

export async function createFixedQuota(vehicleId: string, newQuota: NewFixedQuota): Promise<FixedQuota> {
  const quota = await httpClient.post<FixedQuota>(`/vehicles/${vehicleId}/fixed-quotas`, newQuota)
  return quota
}
