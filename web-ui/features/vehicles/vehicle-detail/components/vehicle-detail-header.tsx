import type { JSX } from "react";
import { BadgeCheck, Droplets, Gauge, Palette, Route } from "lucide-react";

import type { IVehicleDetailHeader } from "@/features/vehicles/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";

export interface IVehicleDetailHeaderProps {
  header: IVehicleDetailHeader;
}

/**
 * Header: left photo + title/plate matching photo height; right meta in two rows.
 */
export function VehicleDetailHeader({
  header,
}: IVehicleDetailHeaderProps): JSX.Element {
  const odometerLabel = `${new Intl.NumberFormat("es-CO").format(header.currentOdometer)} km`;
  const colorLabel = header.color?.trim() || "—";

  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-stretch lg:gap-8">
        {/* Left: photo | title + plate aligned to photo height */}
        <div className="flex shrink-0 gap-4">
          <VehiclePhoto
            className="size-20 shrink-0 self-start rounded-xl sm:size-24"
            iconClassName="size-8"
            label={`Foto de ${header.displayName}`}
          />
          <div className="flex min-h-20 min-w-0 flex-col justify-between self-stretch sm:min-h-24 lg:w-[200px]">
            <h1 className="text-xl font-semibold text-foreground sm:text-2xl">
              {header.displayName}
            </h1>
            <div
              className="inline-flex w-fit items-center rounded-md border-2 border-foreground bg-background px-3 py-1.5 font-mono text-base font-bold tracking-[0.2em] text-foreground uppercase shadow-sm"
              aria-label={`Placa ${header.plate}`}
            >
              {header.plate}
            </div>
          </div>
        </div>

        {/* Right: status + two meta rows */}
        <div className="flex min-w-0 flex-1 flex-col gap-3">
          <div className="flex flex-wrap items-center justify-end gap-2">
            <StatusBadge tone={header.statusTone}>
              {header.statusLabel}
            </StatusBadge>
            {header.verified ? (
              <StatusBadge tone="info" className="gap-1">
                <BadgeCheck className="size-3.5" aria-hidden />
                Verificado
              </StatusBadge>
            ) : null}
          </div>

          <div className="flex flex-1 flex-col justify-center gap-4">
            <dl className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-3">
              <div className="min-w-0">
                <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                  Año
                </dt>
                <dd className="mt-0.5 text-sm font-medium text-foreground">
                  {header.modelYear}
                </dd>
              </div>
              <div className="min-w-0">
                <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                  Combustible
                </dt>
                <dd className="mt-0.5 flex items-start gap-1.5 text-sm font-medium text-foreground">
                  <Droplets
                    className="mt-0.5 size-3.5 shrink-0 text-muted-foreground"
                    aria-hidden
                  />
                  <span className="break-words">{header.fuelTypeLabel}</span>
                </dd>
              </div>
              <div className="min-w-0">
                <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                  Odómetro
                </dt>
                <dd className="mt-0.5 flex items-start gap-1.5 text-sm font-medium text-foreground">
                  <Gauge
                    className="mt-0.5 size-3.5 shrink-0 text-muted-foreground"
                    aria-hidden
                  />
                  <span className="break-words">{odometerLabel}</span>
                </dd>
              </div>
            </dl>

            <dl className="grid grid-cols-1 gap-x-6 gap-y-3 sm:grid-cols-2">
              <div className="min-w-0">
                <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                  Actividad
                </dt>
                <dd className="mt-0.5 flex items-start gap-1.5 text-sm font-medium text-foreground">
                  <Route
                    className="mt-0.5 size-3.5 shrink-0 text-muted-foreground"
                    aria-hidden
                  />
                  <span className="break-words">{header.activityLabel}</span>
                </dd>
              </div>
              <div className="min-w-0">
                <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                  Color
                </dt>
                <dd className="mt-0.5 flex items-start gap-1.5 text-sm font-medium text-foreground">
                  <Palette
                    className="mt-0.5 size-3.5 shrink-0 text-muted-foreground"
                    aria-hidden
                  />
                  <span className="break-words">{colorLabel}</span>
                </dd>
              </div>
            </dl>
          </div>
        </div>
      </div>
    </section>
  );
}
