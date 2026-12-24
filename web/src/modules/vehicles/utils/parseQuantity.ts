const quantityPattern = /^\d+([.,]\d{1,3})?$/

/** "10,5" or "10.5" → 10.5 (gallons, m³ or kWh); null when it is not a positive number. */
export function parseQuantity(text: string): number | null {
  const trimmed = text.trim()
  if (!quantityPattern.test(trimmed)) {
    return null
  }
  const quantity = Number(trimmed.replace(',', '.'))
  if (quantity <= 0) {
    return null
  }
  return quantity
}
