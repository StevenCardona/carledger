/** Only the last four digits of a document number on screen: `···· 4050` (security.md: document numbers are sensitive). */
export function maskDocumentNumber(documentNumber: string): string {
  const visibleDigits = documentNumber.slice(-4)
  return `···· ${visibleDigits}`
}
