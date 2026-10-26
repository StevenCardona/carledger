import type { JSX, ReactNode } from "react";
import Link from "next/link";

import type { PendingUrgencyTone } from "@/features/vehicles/shared/lib/map-pending-item";
import {
  StatusBadge,
  type StatusBadgeTone,
} from "@/shared/components/status-badge";
import { Button } from "@/shared/components/ui/button";
import { cn } from "@/lib/utils";

export interface IPendienteRow {
  id: string;
  title: string;
  vehicleLabel?: string;
  dueLabel: string;
  statusLabel: string;
  urgency: PendingUrgencyTone;
}

export interface IPendientesCardProps {
  title?: string;
  items: readonly IPendienteRow[];
  emptyLabel?: string;
  className?: string;
  footer?: ReactNode;
  onComplete?: (id: string) => void;
  showComplete?: boolean;
}

function urgencyTone(urgency: PendingUrgencyTone): StatusBadgeTone {
  switch (urgency) {
    case "overdue":
      return "destructive";
    case "due_soon":
      return "warning";
    case "ok":
    default:
      return "success";
  }
}

function urgencyDotClass(urgency: PendingUrgencyTone): string {
  switch (urgency) {
    case "overdue":
      return "bg-destructive";
    case "due_soon":
      return "bg-amber-500";
    case "ok":
    default:
      return "bg-success";
  }
}

/**
 * Upcoming pending items card with urgency chips and optional Hecho.
 */
export function PendientesCard({
  title = "Pendientes",
  items,
  emptyLabel = "No tienes pendientes. Agrega el vencimiento de tu SOAT.",
  className,
  footer,
  onComplete,
  showComplete = false,
}: IPendientesCardProps): JSX.Element {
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
              <div className="flex min-w-0 items-start gap-2">
                <span
                  className={cn(
                    "mt-1.5 size-2.5 shrink-0 rounded-full",
                    urgencyDotClass(item.urgency),
                  )}
                  aria-hidden
                />
                <div className="min-w-0">
                  <p className="text-sm font-medium text-foreground">
                    {item.title}
                  </p>
                  {item.vehicleLabel ? (
                    <p className="text-xs text-muted-foreground">
                      {item.vehicleLabel}
                    </p>
                  ) : null}
                  <p className="text-xs text-muted-foreground">{item.dueLabel}</p>
                </div>
              </div>
              <div className="flex items-center gap-2">
                <StatusBadge tone={urgencyTone(item.urgency)}>
                  {item.statusLabel}
                </StatusBadge>
                {showComplete && onComplete ? (
                  <Button
                    type="button"
                    size="sm"
                    variant="outline"
                    className="min-h-11"
                    onClick={() => onComplete(item.id)}
                  >
                    Hecho
                  </Button>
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

export interface IPendientesLinkFooterProps {
  href: string;
  label?: string;
}

export function PendientesLinkFooter({
  href,
  label = "Ver todos los pendientes →",
}: IPendientesLinkFooterProps): JSX.Element {
  return (
    <Link
      href={href}
      className="text-sm font-semibold text-primary hover:underline"
    >
      {label}
    </Link>
  );
}
