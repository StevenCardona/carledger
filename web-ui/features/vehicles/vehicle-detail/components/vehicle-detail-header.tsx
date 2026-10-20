import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";
import {
  BadgeCheck,
  Calendar,
  Droplets,
  Gauge,
  Palette,
  Route,
} from "lucide-react";

import type { IVehicleDetailHeader } from "@/features/vehicles/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";

export interface IVehicleDetailHeaderProps {
  header: IVehicleDetailHeader;
}

interface IMetaTile {
  label: string;
  value: string;
  icon: LucideIcon;
}

/**
 * Single-row header: left identity (photo, title, plate); right status + meta tiles.
 */
export function VehicleDetailHeader({
  header,
}: IVehicleDetailHeaderProps): JSX.Element {
  const meta: readonly IMetaTile[] = [
    {
      label: "Año",
      value: String(header.modelYear),
      icon: Calendar,
    },
    {
      label: "Odómetro",
      value: `${new Intl.NumberFormat("es-CO").format(header.currentOdometer)} km`,
      icon: Gauge,
    },
    {
      label: "Combustible",
      value: header.fuelTypeLabel,
      icon: Droplets,
    },
    {
      label: "Actividad",
      value: header.activityLabel,
      icon: Route,
    },
    {
      label: "Color",
      value: header.color?.trim() || "—",
      icon: Palette,
    },
  ];

  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-stretch lg:gap-6">
        {/* Left: photo + title + plate */}
        <div className="flex shrink-0 gap-3 lg:w-[220px] lg:flex-col lg:gap-3">
          <VehiclePhoto
            className="size-20 shrink-0 rounded-xl sm:size-24 lg:size-28"
            iconClassName="size-8"
            label={`Foto de ${header.displayName}`}
          />
          <div className="min-w-0 space-y-2">
            <h1 className="text-xl font-semibold text-foreground sm:text-2xl">
              {header.displayName}
            </h1>
            <div
              className="inline-flex items-center rounded-md border-2 border-foreground bg-background px-3 py-1.5 font-mono text-sm font-bold tracking-[0.22em] text-foreground uppercase shadow-sm sm:text-base"
              aria-label={`Placa ${header.plate}`}
            >
              {header.plate}
            </div>
          </div>
        </div>

        {/* Right: status + meta grid */}
        <div className="flex min-w-0 flex-1 flex-col gap-3">
          <div className="flex flex-wrap items-center justify-end gap-2 lg:min-h-[1.75rem]">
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

          <dl className="grid flex-1 grid-cols-2 gap-2 sm:grid-cols-3 lg:grid-cols-5 lg:gap-3">
            {meta.map((item) => {
              const Icon = item.icon;
              return (
                <div
                  key={item.label}
                  className="flex min-w-0 flex-col rounded-xl bg-muted/30 p-3 ring-1 ring-border/60"
                >
                  <div className="flex items-start justify-between gap-2">
                    <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                      {item.label}
                    </dt>
                    <span className="flex size-9 shrink-0 items-center justify-center rounded-xl bg-accent text-primary">
                      <Icon className="size-4" aria-hidden />
                    </span>
                  </div>
                  <dd className="mt-2 truncate text-sm font-semibold text-foreground">
                    {item.value}
                  </dd>
                </div>
              );
            })}
          </dl>
        </div>
      </div>
    </section>
  );
}
