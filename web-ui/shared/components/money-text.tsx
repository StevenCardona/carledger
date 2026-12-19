import type { JSX } from "react";

import { formatCop } from "@/shared/lib/format-cop";
import { cn } from "@/lib/utils";

export type MoneyTone = "default" | "success" | "destructive" | "muted";

export interface IMoneyTextProps {
  amount: number | null | undefined;
  currency?: string;
  className?: string;
  tone?: MoneyTone;
  emptyLabel?: string;
  /** When true, shows −$ / +$ (mixed lists). */
  signed?: boolean;
}

/**
 * Formats COP amounts with Colombia thousand separators (design §6.4).
 * Prefer {@link formatCop} for non-React callers.
 */
export function formatMoneyAmount(
  amount: number,
  currency: string = "COP",
  options?: { signed?: boolean },
): string {
  if (currency === "COP") {
    return formatCop(amount, { signed: options?.signed });
  }

  const formatted = new Intl.NumberFormat("es-CO", {
    minimumFractionDigits: 0,
    maximumFractionDigits: 0,
  }).format(Math.abs(amount));

  if (options?.signed) {
    if (amount > 0) {
      return `+${formatted} ${currency}`;
    }
    if (amount < 0) {
      return `−${formatted} ${currency}`;
    }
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
  signed = false,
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
      {formatMoneyAmount(amount, currency, { signed })}
    </span>
  );
}
