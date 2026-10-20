import type { JSX, ReactNode } from "react";
import type { LucideIcon } from "lucide-react";

import { MoneyText, type MoneyTone } from "@/shared/components/money-text";
import { cn } from "@/lib/utils";

export interface IMetricCardProps {
  label: string;
  icon?: LucideIcon;
  amount?: number | null;
  currency?: string;
  value?: ReactNode;
  tone?: MoneyTone;
  footer?: ReactNode;
  className?: string;
}

/**
 * KPI card: label, optional icon, large Number-style value, optional footer.
 */
export function MetricCard({
  label,
  icon: Icon,
  amount,
  currency = "COP",
  value,
  tone = "default",
  footer,
  className,
}: IMetricCardProps): JSX.Element {
  return (
    <article
      className={cn(
        "rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60",
        className,
      )}
    >
      <div className="flex items-start justify-between gap-3">
        <p className="text-sm font-medium text-muted-foreground">{label}</p>
        {Icon ? (
          <span className="flex size-9 items-center justify-center rounded-xl bg-accent text-primary">
            <Icon className="size-4" aria-hidden />
          </span>
        ) : null}
      </div>
      <div className="mt-3 text-[28px] leading-9 font-bold tracking-tight">
        {value ?? (
          <MoneyText amount={amount} currency={currency} tone={tone} />
        )}
      </div>
      {footer ? (
        <div className="mt-2.5 text-sm text-muted-foreground">{footer}</div>
      ) : null}
    </article>
  );
}
