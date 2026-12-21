import { httpClient } from '@/shared/api/httpClient'
import type { Municipality } from '../models/municipality'
import type { VehicleCatalog } from '../models/vehicleCatalog'

/** The vehicle types and modalities of v1 (short, not paged). */
export async function getVehicleCatalog(signal?: AbortSignal): Promise<VehicleCatalog> {
  const vehicleCatalog = await httpClient.get<VehicleCatalog>('/catalog/vehicle-types', { signal })
  return vehicleCatalog
}

/** Up to 20 municipalities whose name matches, ignoring accents and capitals. */
export async function searchMunicipalities(query: string, signal?: AbortSignal): Promise<Municipality[]> {
  const municipalities = await httpClient.get<Municipality[]>('/catalog/municipalities', {
    params: { query },
    signal,
  })
  return municipalities
}
