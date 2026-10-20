import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";

import type { FilterChipAccent } from "@/shared/components/filter-chips";
import { MoneyText } from "@/shared/components/money-text";
import {
  StatusBadge,
  type StatusBadgeTone,
} from "@/shared/components/status-badge";
import { cn } from "@/lib/utils";

export interface ITransactionRowProps {
  icon: LucideIcon;
  title: string;
  subtitle?: string;
  categoryLabel?: string;
  categoryTone?: StatusBadgeTone;
  iconAccent?: FilterChipAccent;
  amount: number | null;
  currency?: string;
  dateLabel: string;
  className?: string;
}

const iconAccentClass: Record<FilterChipAccent, string> = {
  primary: "bg-primary/15 text-primary",
  warning: "bg-warning/15 text-warning",
  success: "bg-success/15 text-success",
  muted: "bg-muted text-muted-foreground",
};

/**
 * Compact timeline row: icon, labels, optional category badge, amount and date.
 */
export function TransactionRow({
  icon: Icon,
  title,
  subtitle,
  categoryLabel,
  categoryTone = "info",
  iconAccent = "primary",
  amount,
  currency = "COP",
  dateLabel,
  className,
}: ITransactionRowProps): JSX.Element {
  return (
    <article
      className={cn(
        "flex items-center gap-3 border-b border-border/60 py-2 last:border-0",
        className,
      )}
    >
      <span
        className={cn(
          "flex size-9 shrink-0 items-center justify-center rounded-xl",
          iconAccentClass[iconAccent],
        )}
      >
        <Icon className="size-4" aria-hidden />
      </span>
      <div className="min-w-0 flex-1">
        <div className="flex items-center justify-between gap-3">
          <div className="min-w-0">
            <div className="flex min-w-0 flex-wrap items-center gap-x-2 gap-y-0.5">
              <p className="truncate text-sm font-semibold text-foreground">
                {title}
              </p>
              {categoryLabel ? (
                <StatusBadge tone={categoryTone} className="shrink-0">
                  {categoryLabel}
                </StatusBadge>
              ) : null}
            </div>
            {subtitle ? (
              <p className="truncate text-xs text-muted-foreground">{subtitle}</p>
            ) : null}
          </div>
          <div className="shrink-0 text-right">
            <MoneyText
              amount={amount}
              currency={currency}
              className="text-sm font-semibold"
            />
            <p className="text-xs text-muted-foreground">{dateLabel}</p>
          </div>
        </div>
      </div>
    </article>
  );
}
