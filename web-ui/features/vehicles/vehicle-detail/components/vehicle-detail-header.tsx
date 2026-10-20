import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";
import {
  BadgeCheck,
  Droplets,
  Gauge,
  Palette,
  Route,
} from "lucide-react";

import type { IVehicleDetailHeader } from "@/features/vehicles/shared/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";

export interface IVehicleDetailHeaderProps {
  header: IVehicleDetailHeader;
}

function MetaCell({
  label,
  value,
  icon: Icon,
}: {
  label: string;
  value: string;
  icon?: LucideIcon;
}): JSX.Element {
  return (
    <div className="min-w-0">
      <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
        {label}
      </dt>
      <dd className="mt-0.5 flex items-start gap-1.5 text-sm font-medium text-foreground">
        {Icon ? (
          <Icon
            className="mt-0.5 size-3.5 shrink-0 text-muted-foreground"
            aria-hidden
          />
        ) : null}
        <span className="break-words">{value}</span>
      </dd>
    </div>
  );
}

/**
 * Compact header: photo + title/status/plate; meta in a 3x2 column grid.
 */
export function VehicleDetailHeader({
  header,
}: IVehicleDetailHeaderProps): JSX.Element {
  const odometerLabel = `${new Intl.NumberFormat("es-CO").format(header.currentOdometer)} km`;
  const colorLabel = header.color?.trim() || "—";

  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:gap-8">
        {/* Left: photo + compact identity */}
        <div className="flex shrink-0 items-center gap-3">
          <VehiclePhoto
            className="size-20 shrink-0 rounded-xl sm:size-24"
            iconClassName="size-8"
            label={`Foto de ${header.displayName}`}
            src={header.photoUrl}
          />
          <div className="min-w-0 space-y-1.5">
            <div className="flex flex-wrap items-center gap-2">
              <h1 className="text-xl font-semibold text-foreground sm:text-2xl">
                {header.displayName}
              </h1>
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
            <div
              className="inline-flex w-fit items-center rounded-md border-2 border-foreground bg-background px-3 py-1.5 font-mono text-base font-bold tracking-[0.2em] text-foreground uppercase shadow-sm"
              aria-label={`Placa ${header.plate}`}
            >
              {header.plate}
            </div>
          </div>
        </div>

        {/* Right: single 3-column x 2-row meta grid */}
        <dl className="grid min-w-0 flex-1 grid-cols-2 gap-x-6 gap-y-3 sm:grid-cols-3">
          <MetaCell label="Año" value={String(header.modelYear)} />
          <MetaCell
            label="Combustible"
            value={header.fuelTypeLabel}
            icon={Droplets}
          />
          <MetaCell label="Odómetro" value={odometerLabel} icon={Gauge} />
          <MetaCell
            label="Actividad"
            value={header.activityLabel}
            icon={Route}
          />
          <MetaCell label="Color" value={colorLabel} icon={Palette} />
        </dl>
      </div>
    </section>
  );
}
