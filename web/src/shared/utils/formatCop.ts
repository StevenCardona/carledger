const copNumberFormat = new Intl.NumberFormat('es-CO', {
  minimumFractionDigits: 0,
  maximumFractionDigits: 0,
  useGrouping: 'always',
})

interface FormatCopOptions {
  /** Adds `+` to incomes and `−` to expenses, for mixed lists (DESIGN §4). */
  signed?: boolean
}

/** Money in COP as DESIGN §4 shows it: `$1.220.965`, never `$ -125.520`; with `signed`, `+$28.000` / `−$40.965`. */
export function formatCop(amount: number, options?: FormatCopOptions): string {
  const digits = copNumberFormat.format(Math.abs(amount))
  if (options?.signed !== true) {
    if (amount < 0) {
      return `−$${digits}`
    }
    return `$${digits}`
  }
  if (amount > 0) {
    return `+$${digits}`
  }
  if (amount < 0) {
    return `−$${digits}`
  }
  return `$${digits}`
}
