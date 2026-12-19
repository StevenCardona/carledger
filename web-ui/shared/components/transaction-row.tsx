import type { JSX, ReactNode } from "react";
import type { LucideIcon } from "lucide-react";

import type { FilterChipAccent } from "@/shared/components/filter-chips";
import { MoneyText, type MoneyTone } from "@/shared/components/money-text";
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
  /** Optional control next to the title (e.g. attachment preview). */
  titleAccessory?: ReactNode;
  actions?: ReactNode;
  className?: string;
}

const iconAccentClass: Record<FilterChipAccent, string> = {
  primary: "bg-primary/15 text-primary",
  warning: "bg-warning/15 text-warning",
  success: "bg-success/15 text-success",
  info: "bg-info/15 text-info",
  muted: "bg-muted text-muted-foreground",
};

function amountTone(amount: number | null): MoneyTone {
  if (amount == null || amount === 0) {
    return "default";
  }
  // Design §6.4: incomes green; expenses keep default text (signed −$).
  if (amount > 0) {
    return "success";
  }
  return "default";
}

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
  titleAccessory,
  actions,
  className,
}: ITransactionRowProps): JSX.Element {
  return (
    <article
      className={cn(
        "flex items-center gap-3.5 border-b border-border/60 py-3 last:border-0",
        className,
      )}
    >
      <span
        className={cn(
          "flex size-10 shrink-0 items-center justify-center rounded-xl",
          iconAccentClass[iconAccent],
        )}
      >
        <Icon className="size-4" aria-hidden />
      </span>
      <div className="min-w-0 flex-1">
        <div className="flex items-center justify-between gap-3">
          <div className="min-w-0">
            <div className="flex min-w-0 flex-wrap items-center gap-x-2 gap-y-0.5">
              <p className="truncate text-base font-semibold text-foreground">
                {title}
              </p>
              {titleAccessory}
              {categoryLabel ? (
                <StatusBadge tone={categoryTone} className="shrink-0">
                  {categoryLabel}
                </StatusBadge>
              ) : null}
            </div>
            {subtitle ? (
              <p className="mt-0.5 truncate text-sm text-muted-foreground">
                {subtitle}
              </p>
            ) : null}
          </div>
          <div className="shrink-0 text-right">
            <MoneyText
              amount={amount}
              currency={currency}
              tone={amountTone(amount)}
              signed={amount != null && amount !== 0}
              className="text-sm font-semibold"
            />
            <p className="text-xs text-muted-foreground">{dateLabel}</p>
            {actions ? (
              <div className="mt-1.5 flex justify-end gap-2">{actions}</div>
            ) : null}
          </div>
        </div>
      </div>
    </article>
  );
}
