import { formatCop } from "@/shared/lib/format-cop";

/**
 * Builds comparison phrases per design §6.6 (pesos, never %).
 */
export function expensesComparisonPhrase(
  delta: number | null | undefined,
  previousLabel: string | null | undefined,
): string | null {
  if (delta == null || !previousLabel) {
    return null;
  }
  const label = previousLabel.toLowerCase();
  if (delta > 0) {
    return `↑ ${formatCop(delta)} más que ${label}`;
  }
  if (delta < 0) {
    return `↓ ${formatCop(Math.abs(delta))} menos que ${label}`;
  }
  return `Igual que ${label}`;
}

export function incomesComparisonPhrase(
  delta: number | null | undefined,
  previousLabel: string | null | undefined,
): string | null {
  return expensesComparisonPhrase(delta, previousLabel);
}

export function resultComparisonPhrase(
  resultKind: string | null | undefined,
  delta: number | null | undefined,
  previousLabel: string | null | undefined,
): string | null {
  if (delta == null || !previousLabel) {
    return null;
  }
  const label = previousLabel.toLowerCase();
  if (resultKind === "profit") {
    if (delta > 0) {
      return `Mejor que ${label} por ${formatCop(delta)}`;
    }
    if (delta < 0) {
      return `Peor que ${label} por ${formatCop(Math.abs(delta))}`;
    }
    return `Igual que ${label}`;
  }
  if (resultKind === "netCost") {
    if (delta > 0) {
      return `${formatCop(delta)} más que ${label}`;
    }
    if (delta < 0) {
      return `${formatCop(Math.abs(delta))} menos que ${label}`;
    }
    return `Igual que ${label}`;
  }
  return null;
}
