import { httpClient } from '@/shared/api/httpClient'
import type {
  MaintenancePlan,
  MaintenanceType,
  NewMaintenance,
  PlanItemChange,
  Workshop,
  WorkshopComparison,
} from '../models/maintenance'

export async function getMaintenanceTypes(signal?: AbortSignal): Promise<MaintenanceType[]> {
  const types = await httpClient.get<MaintenanceType[]>('/catalog/maintenance-types', { signal })
  return types
}

export async function getMaintenancePlan(vehicleId: string, signal?: AbortSignal): Promise<MaintenancePlan> {
  const plan = await httpClient.get<MaintenancePlan>(`/vehicles/${vehicleId}/maintenance-plan`, { signal })
  return plan
}

export async function updatePlanItem(
  vehicleId: string,
  maintenanceTypeId: string,
  change: PlanItemChange,
): Promise<MaintenancePlan> {
  const plan = await httpClient.put<MaintenancePlan>(
    `/vehicles/${vehicleId}/maintenance-plan/${maintenanceTypeId}`,
    change,
  )
  return plan
}

/** Saves the record; returns its id for the optional receipt. */
export async function createMaintenance(vehicleId: string, maintenance: NewMaintenance): Promise<string> {
  const record = await httpClient.post<{ id: string }>(`/vehicles/${vehicleId}/maintenance`, maintenance)
  return record.id
}

export async function uploadMaintenanceReceipt(vehicleId: string, recordId: string, file: File): Promise<void> {
  const formData = new FormData()
  formData.append('file', file)
  await httpClient.post(`/vehicles/${vehicleId}/maintenance/${recordId}/receipt`, formData)
}

export async function searchWorkshops(query: string, signal?: AbortSignal): Promise<Workshop[]> {
  const workshops = await httpClient.get<Workshop[]>('/workshops', { params: { query }, signal })
  return workshops
}

export async function getWorkshopComparisons(vehicleId: string, signal?: AbortSignal): Promise<WorkshopComparison[]> {
  const comparisons = await httpClient.get<WorkshopComparison[]>(`/vehicles/${vehicleId}/workshop-comparisons`, {
    signal,
  })
  return comparisons
}
