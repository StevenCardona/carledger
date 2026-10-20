import type { JSX } from "react";

import type { IServiceProgress } from "@/features/vehicles/shared/types/vehicle-detail";
import { cn } from "@/lib/utils";

export interface IServiceProgressProps {
  progress: IServiceProgress;
  className?: string;
}

/**
 * Next-service progress bar (odometer vs target).
 */
export function ServiceProgress({
  progress,
  className,
}: IServiceProgressProps): JSX.Element {
  const clamped = Math.min(100, Math.max(0, progress.progressPercent));

  return (
    <div
      className={cn(
        "rounded-xl bg-muted/40 px-3 py-3 ring-1 ring-border/40",
        className,
      )}
    >
      <div className="flex items-center justify-between gap-2 text-sm">
        <p className="font-medium text-foreground">{progress.label}</p>
        <p className="text-muted-foreground">
          En {new Intl.NumberFormat("es-CO").format(progress.remainingKm)} km
        </p>
      </div>
      <div className="mt-2 h-2 overflow-hidden rounded-full bg-muted">
        <div
          className="h-full rounded-full bg-primary"
          style={{ width: `${clamped}%` }}
        />
      </div>
    </div>
  );
}
