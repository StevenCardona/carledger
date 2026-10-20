import type { JSX } from "react";
import { BadgeCheck, Droplets, Gauge } from "lucide-react";

import type { IVehicleDetailHeader } from "@/features/vehicles/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";

export interface IVehicleDetailHeaderProps {
  header: IVehicleDetailHeader;
}

/**
 * Vehicle identity header: photo, name, plate, odometer, fuel.
 */
export function VehicleDetailHeader({
  header,
}: IVehicleDetailHeaderProps): JSX.Element {
  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <div className="flex min-w-0 gap-4">
        <VehiclePhoto
          className="size-20 shrink-0 rounded-xl sm:size-24"
          iconClassName="size-8"
          label={`Foto de ${header.displayName}`}
        />
        <div className="min-w-0 space-y-2">
          <div className="flex flex-wrap items-center gap-2">
            <h1 className="text-xl font-semibold text-foreground sm:text-2xl">
              {header.displayName}
            </h1>
            <StatusBadge tone={header.statusTone}>{header.statusLabel}</StatusBadge>
            {header.verified ? (
              <StatusBadge tone="info" className="gap-1">
                <BadgeCheck className="size-3.5" aria-hidden />
                Verificado
              </StatusBadge>
            ) : null}
          </div>
          <p className="text-sm font-semibold tracking-wide text-muted-foreground">
            {header.plate}
          </p>
          <div className="flex flex-wrap gap-x-4 gap-y-1 text-sm text-muted-foreground">
            <span>{header.modelYear}</span>
            <span className="inline-flex items-center gap-1.5">
              <Gauge className="size-3.5" aria-hidden />
              {new Intl.NumberFormat("es-CO").format(header.currentOdometer)} km
            </span>
            <span className="inline-flex items-center gap-1.5">
              <Droplets className="size-3.5" aria-hidden />
              {header.fuelTypeLabel}
            </span>
          </div>
        </div>
      </div>
    </section>
  );
}
