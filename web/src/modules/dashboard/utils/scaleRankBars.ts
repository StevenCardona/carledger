import type { VehicleMonth } from '../models/dashboardSummary'

/** The bar of each vehicle in the ranking: its left over against the largest one, in percent (at least 2). */
export function scaleRankBars(vehicles: VehicleMonth[]): number[] {
  const largest = vehicles.reduce((current, vehicle) => {
    return Math.max(current, Math.abs(vehicle.leftOver))
  }, 0)
  return vehicles.map((vehicle) => {
    if (largest === 0) {
      return 0
    }
    const percent = Math.round((Math.abs(vehicle.leftOver) / largest) * 100)
    return Math.max(percent, 2)
  })
}
