const visibleCharacters = 4

/**
 * Shows only the end of a document number: `1.020.457.788` → `···· 7788` (security.md: numbers stay private).
 * Letters stay, because a foreign document can have them.
 */
export function maskDocumentNumber(documentNumber: string): string {
  const characters = documentNumber.replace(/[^\p{L}\p{N}]/gu, '')
  return `···· ${characters.slice(-visibleCharacters)}`
}
