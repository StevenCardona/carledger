import type { AssignmentRole } from './vehicleDetail'

/** `Assignment` (api-reference, BC-08): who drives or helps on a vehicle and since when. */
export interface Assignment {
  id: string
  vehicleId: string
  plate: string
  personId: string
  personName: string
  role: AssignmentRole
  validFrom: string
  /** Null = current. */
  validTo: string | null
  /** `assignment.licence_category`, `assignment.driver_elsewhere`: they never block. */
  warnings: { code: string; detail: string }[]
}

/** `GET /api/vehicles/{id}/assignments`, newest first. */
export interface VehicleAssignments {
  current: Assignment[]
  history: Assignment[]
}

export interface NewAssignment {
  personId: string
  role: AssignmentRole
  validFrom: string
}
