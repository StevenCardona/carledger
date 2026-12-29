const kmPerUnitFormat = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 1 })

/** Km per gallon, m³ or kWh with one decimal: `41,5`. */
export function formatKmPerUnit(kmPerUnit: number): string {
  return kmPerUnitFormat.format(kmPerUnit)
}
