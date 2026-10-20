import type { JSX, ReactNode } from "react";
import Link from "next/link";

import {
  StatusBadge,
  type StatusBadgeTone,
} from "@/shared/components/status-badge";
import { cn } from "@/lib/utils";

export type ReminderUrgency = "urgent" | "soon" | "ok";

export interface IReminderRow {
  id: string;
  title: string;
  dueLabel: string;
  statusLabel: string;
  urgency: ReminderUrgency;
  actionLabel?: string;
  actionHref?: string;
}

export interface IRemindersCardProps {
  title?: string;
  items: readonly IReminderRow[];
  emptyLabel?: string;
  className?: string;
  footer?: ReactNode;
}

function urgencyTone(urgency: ReminderUrgency): StatusBadgeTone {
  switch (urgency) {
    case "urgent":
      return "destructive";
    case "soon":
      return "warning";
    case "ok":
    default:
      return "success";
  }
}

/**
 * Upcoming reminders / vencimientos card with status chips per row.
 */
export function RemindersCard({
  title = "Próximos vencimientos",
  items,
  emptyLabel = "No hay vencimientos próximos.",
  className,
  footer,
}: IRemindersCardProps): JSX.Element {
  return (
    <section
      className={cn(
        "rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60",
        className,
      )}
    >
      <h2 className="text-base font-semibold text-foreground">{title}</h2>

      {items.length === 0 ? (
        <p className="mt-4 text-sm text-muted-foreground">{emptyLabel}</p>
      ) : (
        <ul className="mt-4 space-y-3">
          {items.map((item) => (
            <li
              key={item.id}
              className="flex flex-wrap items-center justify-between gap-2 border-b border-border/60 pb-3 last:border-0 last:pb-0"
            >
              <div className="min-w-0">
                <p className="text-sm font-medium text-foreground">{item.title}</p>
                <p className="text-xs text-muted-foreground">{item.dueLabel}</p>
              </div>
              <div className="flex items-center gap-2">
                <StatusBadge tone={urgencyTone(item.urgency)}>
                  {item.statusLabel}
                </StatusBadge>
                {item.actionLabel && item.actionHref ? (
                  <Link
                    href={item.actionHref}
                    className="text-xs font-semibold text-primary hover:underline"
                  >
                    {item.actionLabel}
                  </Link>
                ) : null}
              </div>
            </li>
          ))}
        </ul>
      )}

      {footer ? <div className="mt-4">{footer}</div> : null}
    </section>
  );
}
