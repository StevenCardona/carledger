import type { DocumentSide } from '../models/vehicleDocument'
import type { HistoryFilter } from '../models/vehicleHistory'

/** React Query keys of the vehicles module; `all` is invalidated when a vehicle changes. */
export const vehicleQueryKeys = {
  all: ['vehicles'] as const,
  list: (type: string | null) => {
    return ['vehicles', 'list', type] as const
  },
  detail: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'detail'] as const
  },
  summary: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'summary'] as const
  },
  trend: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'trend'] as const
  },
  history: (vehicleId: string, filter: HistoryFilter) => {
    return ['vehicles', vehicleId, 'history', filter] as const
  },
  obligations: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'obligations'] as const
  },
  restriction: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'restriction'] as const
  },
  quotas: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'quotas'] as const
  },
  expenseConcepts: ['catalog', 'expense-concepts'] as const,
  maintenanceTypes: ['catalog', 'maintenance-types'] as const,
  maintenancePlan: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'maintenance-plan'] as const
  },
  workshopComparisons: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'workshop-comparisons'] as const
  },
  workshops: (query: string) => {
    return ['vehicles', 'workshops', query] as const
  },
  assignments: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'assignments'] as const
  },
  documents: (vehicleId: string) => {
    return ['vehicles', vehicleId, 'documents'] as const
  },
  documentImage: (vehicleId: string, documentId: string, side: DocumentSide) => {
    return ['vehicles', vehicleId, 'documents', documentId, side] as const
  },
  photo: (vehicleId: string, photoId: string) => {
    return ['vehicles', vehicleId, 'photos', photoId] as const
  },
  catalog: ['catalog', 'vehicle-types'] as const,
  municipalities: (query: string) => {
    return ['catalog', 'municipalities', query] as const
  },
}
