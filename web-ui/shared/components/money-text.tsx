import type { JSX } from "react";

import { cn } from "@/lib/utils";

export type MoneyTone = "default" | "success" | "destructive" | "muted";

export interface IMoneyTextProps {
  amount: number | null | undefined;
  currency?: string;
  className?: string;
  tone?: MoneyTone;
  emptyLabel?: string;
}

/**
 * Formats COP (or other) amounts with Colombia thousand separators.
 */
export function formatMoneyAmount(
  amount: number,
  currency: string = "COP",
): string {
  const formatted = new Intl.NumberFormat("es-CO", {
    minimumFractionDigits: 0,
    maximumFractionDigits: 0,
  }).format(amount);

  if (currency === "COP") {
    return `$ ${formatted}`;
  }

  return `${formatted} ${currency}`;
}

/**
 * Reusable money display using the design-system Number style when large.
 */
export function MoneyText({
  amount,
  currency = "COP",
  className,
  tone = "default",
  emptyLabel = "—",
}: IMoneyTextProps): JSX.Element {
  if (amount === null || amount === undefined) {
    return (
      <span className={cn("text-muted-foreground", className)}>{emptyLabel}</span>
    );
  }

  const toneClass =
    tone === "success"
      ? "text-success/90"
      : tone === "destructive"
        ? "text-destructive/85"
        : tone === "muted"
          ? "text-muted-foreground"
          : "text-foreground";

  return (
    <span className={cn(toneClass, className)}>
      {formatMoneyAmount(amount, currency)}
    </span>
  );
}
