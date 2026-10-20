import type { JSX } from "react";

import type { IRegulatoryStatusRow } from "@/features/vehicles/shared/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { cn } from "@/lib/utils";

export interface IRegulatoryStatusRowProps {
  rows: readonly IRegulatoryStatusRow[];
  className?: string;
}

/**
 * Compact SOAT / tecnomecánica / tax status chips.
 */
export function RegulatoryStatusRow({
  rows,
  className,
}: IRegulatoryStatusRowProps): JSX.Element {
  if (rows.length === 0) {
    return (
      <p className={cn("text-sm text-muted-foreground", className)}>
        Sin estado reglamentario registrado.
      </p>
    );
  }

  return (
    <ul className={cn("flex flex-wrap gap-2", className)}>
      {rows.map((row) => (
        <li key={row.id}>
          <StatusBadge tone={row.tone}>
            {row.label}: {row.statusLabel}
          </StatusBadge>
        </li>
      ))}
    </ul>
  );
}
