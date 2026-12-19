/**
 * Formats COP amounts per design §6.4: `$1.220.965`, optional `−$…` / `+$…`.
 * Never `$ -125.520` (space after currency symbol).
 */
export function formatCop(
  value: number,
  options?: { signed?: boolean },
): string {
  const abs = Math.abs(value);
  const formatted = new Intl.NumberFormat("es-CO", {
    minimumFractionDigits: 0,
    maximumFractionDigits: 0,
  }).format(abs);

  if (!options?.signed) {
    return `$${formatted}`;
  }

  if (value > 0) {
    return `+$${formatted}`;
  }
  if (value < 0) {
    return `−$${formatted}`;
  }
  return `$${formatted}`;
}
