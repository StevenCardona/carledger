import { httpClient } from '@/shared/api/httpClient'
import type { Assignment, NewAssignment, VehicleAssignments } from '../models/assignment'

export async function getVehicleAssignments(vehicleId: string, signal?: AbortSignal): Promise<VehicleAssignments> {
  const assignments = await httpClient.get<VehicleAssignments>(`/vehicles/${vehicleId}/assignments`, { signal })
  return assignments
}

export async function assignPerson(vehicleId: string, assignment: NewAssignment): Promise<Assignment> {
  const created = await httpClient.post<Assignment>(`/vehicles/${vehicleId}/assignments`, assignment)
  return created
}

/** "Quitar": the assignment ends today and moves to "Antes". */
export async function endAssignment(assignmentId: string): Promise<Assignment> {
  const ended = await httpClient.post<Assignment>(`/assignments/${assignmentId}/end`, {})
  return ended
}
