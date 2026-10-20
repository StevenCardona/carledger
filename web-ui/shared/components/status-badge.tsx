import type { JSX, ReactNode } from "react";

import { cn } from "@/lib/utils";

export type StatusBadgeTone =
  | "success"
  | "warning"
  | "destructive"
  | "info"
  | "muted";

export interface IStatusBadgeProps {
  children: ReactNode;
  tone?: StatusBadgeTone;
  className?: string;
}

function toneClasses(tone: StatusBadgeTone): string {
  switch (tone) {
    case "success":
      return "bg-success/10 text-success";
    case "warning":
      return "bg-warning/10 text-warning";
    case "destructive":
      return "bg-destructive/10 text-destructive";
    case "info":
      return "bg-info/10 text-info";
    case "muted":
    default:
      return "bg-muted text-muted-foreground";
  }
}

/**
 * Pill status badge with semantic tone colors from the design system.
 */
export function StatusBadge({
  children,
  tone = "muted",
  className,
}: IStatusBadgeProps): JSX.Element {
  return (
    <span
      className={cn(
        "inline-flex items-center rounded-full px-2.5 py-1 text-xs font-semibold",
        toneClasses(tone),
        className,
      )}
    >
      {children}
    </span>
  );
}
