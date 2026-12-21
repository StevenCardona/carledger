const visibleDigits = 4

/** Shows only the last digits of a document number: `1020457788` → `···· 7788` (security.md: numbers stay private). */
export function maskDocumentNumber(documentNumber: string): string {
  const digits = documentNumber.replace(/\D/g, '')
  const lastDigits = digits.slice(-visibleDigits)
  return `···· ${lastDigits}`
}
