import type { FuelType } from '../models/cardReading'
import type { FuelUnit } from '../models/movement'

/** What the vehicle is filled with by default: gallons, m³ of gas or kWh. */
export function readFuelUnit(fuel: FuelType): FuelUnit {
  if (fuel === 'NaturalGas') {
    return 'CubicMeter'
  }
  if (fuel === 'Electric') {
    return 'KilowattHour'
  }
  return 'Gallon'
}

/** The units a vehicle can use: a car with gasoline and gas fills both. */
export function readFuelUnits(fuel: FuelType): FuelUnit[] {
  if (fuel === 'GasolineNaturalGas') {
    return ['Gallon', 'CubicMeter']
  }
  if (fuel === 'Hybrid') {
    return ['Gallon', 'KilowattHour']
  }
  return [readFuelUnit(fuel)]
}
