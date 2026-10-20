import type { JSX } from "react";

import { cn } from "@/lib/utils";

export interface ICategoryBarSegment {
  id: string;
  label: string;
  /** Share of the bar 0–100. */
  percent: number;
  colorClass: string;
}

export interface ICategoryBarMonth {
  id: string;
  label: string;
  segments: readonly ICategoryBarSegment[];
}

export interface ICategoryBarChartProps {
  title?: string;
  months: readonly ICategoryBarMonth[];
  legend: readonly { id: string; label: string; colorClass: string }[];
  emptyLabel?: string;
  className?: string;
}

/**
 * Simple stacked CSS bar chart for expense categories (no chart library).
 */
export function CategoryBarChart({
  title = "Gastos por categoría",
  months,
  legend,
  emptyLabel = "Sin datos de gastos en el periodo.",
  className,
}: ICategoryBarChartProps): JSX.Element {
  return (
    <section
      className={cn(
        "rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60",
        className,
      )}
    >
      <h2 className="text-base font-semibold text-foreground">{title}</h2>

      {months.length === 0 ? (
        <p className="mt-4 text-sm text-muted-foreground">{emptyLabel}</p>
      ) : (
        <>
          <div className="mt-6 flex h-40 items-end justify-between gap-2 sm:gap-3">
            {months.map((month) => (
              <div
                key={month.id}
                className="flex h-full flex-1 flex-col items-center justify-end gap-2"
              >
                <div className="flex h-full w-full max-w-10 flex-col-reverse overflow-hidden rounded-md bg-muted/60">
                  {month.segments.map((segment) => (
                    <div
                      key={segment.id}
                      className={cn("w-full", segment.colorClass)}
                      style={{ height: `${Math.max(segment.percent, 0)}%` }}
                      title={`${segment.label}: ${segment.percent}%`}
                    />
                  ))}
                </div>
                <span className="text-[10px] font-medium text-muted-foreground sm:text-xs">
                  {month.label}
                </span>
              </div>
            ))}
          </div>

          <ul className="mt-4 flex flex-wrap gap-3">
            {legend.map((item) => (
              <li
                key={item.id}
                className="inline-flex items-center gap-1.5 text-xs text-muted-foreground"
              >
                <span
                  className={cn("size-2.5 rounded-sm", item.colorClass)}
                  aria-hidden
                />
                {item.label}
              </li>
            ))}
          </ul>
        </>
      )}
    </section>
  );
}
