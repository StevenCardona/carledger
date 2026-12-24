import type { VehicleDetail } from '../models/vehicleDetail'

export type MissingFact = 'taxAppraisal' | 'purchasePrice' | 'purchaseDate'

/** "Completa tu ficha": the editable facts still empty, in the order they help the calculations most. */
export function findMissingFacts(vehicle: VehicleDetail): MissingFact[] {
  const missingFacts: MissingFact[] = []
  if (vehicle.taxAppraisal === null) {
    missingFacts.push('taxAppraisal')
  }
  if (vehicle.purchasePrice === null) {
    missingFacts.push('purchasePrice')
  }
  if (vehicle.purchaseDate === null) {
    missingFacts.push('purchaseDate')
  }
  return missingFacts
}
