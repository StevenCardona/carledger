import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";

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
  amount: number | null;
  currency?: string;
  dateLabel: string;
  className?: string;
}

/**
 * Timeline / history row: icon, labels, category badge, amount and date.
 */
export function TransactionRow({
  icon: Icon,
  title,
  subtitle,
  categoryLabel,
  categoryTone = "info",
  amount,
  currency = "COP",
  dateLabel,
  className,
}: ITransactionRowProps): JSX.Element {
  return (
    <article
      className={cn(
        "flex items-start gap-3 border-b border-border/60 py-3 last:border-0",
        className,
      )}
    >
      <span className="flex size-10 shrink-0 items-center justify-center rounded-xl bg-accent text-primary">
        <Icon className="size-4" aria-hidden />
      </span>
      <div className="min-w-0 flex-1">
        <div className="flex flex-wrap items-start justify-between gap-2">
          <div className="min-w-0">
            <p className="truncate text-sm font-semibold text-foreground">
              {title}
            </p>
            {subtitle ? (
              <p className="truncate text-xs text-muted-foreground">{subtitle}</p>
            ) : null}
          </div>
          <div className="text-right">
            <MoneyText
              amount={amount}
              currency={currency}
              className="text-sm font-semibold"
            />
            <p className="text-xs text-muted-foreground">{dateLabel}</p>
          </div>
        </div>
        {categoryLabel ? (
          <div className="mt-2">
            <StatusBadge tone={categoryTone}>{categoryLabel}</StatusBadge>
          </div>
        ) : null}
      </div>
    </article>
  );
}
