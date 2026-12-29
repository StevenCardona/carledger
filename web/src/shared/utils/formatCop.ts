const copNumberFormat = new Intl.NumberFormat('es-CO', {
  minimumFractionDigits: 0,
  maximumFractionDigits: 0,
  useGrouping: 'always',
})

interface FormatCopOptions {
  /** Adds `+` to what came in, for mixed lists (DESIGN §4). */
  signed?: boolean
}

/**
 * Money in COP as DESIGN §4 shows it: `$1.220.965`; with `signed`, `+$28.000`.
 * A negative amount has no "−": whoever shows it paints it red, next to a word that says what it is (D-41).
 */
export function formatCop(amount: number, options?: FormatCopOptions): string {
  const digits = copNumberFormat.format(Math.abs(amount))
  if (options?.signed === true && amount > 0) {
    return `+$${digits}`
  }
  return `$${digits}`
}
