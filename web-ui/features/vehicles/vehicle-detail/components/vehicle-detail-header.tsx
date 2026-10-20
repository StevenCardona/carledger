import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";
import {
  BadgeCheck,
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

interface IMetaItem {
  label: string;
  value: string;
  icon?: LucideIcon;
}

/**
 * Single-row header: left photo/title/plate; right status + meta (previous light style).
 */
export function VehicleDetailHeader({
  header,
}: IVehicleDetailHeaderProps): JSX.Element {
  const meta: readonly IMetaItem[] = [
    { label: "Año", value: String(header.modelYear) },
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
      <div className="flex flex-col gap-4 lg:flex-row lg:items-start lg:gap-8">
        {/* Left: photo + title + plate */}
        <div className="flex shrink-0 gap-4 lg:w-[240px] lg:flex-col lg:gap-3">
          <VehiclePhoto
            className="size-20 shrink-0 rounded-xl sm:size-24"
            iconClassName="size-8"
            label={`Foto de ${header.displayName}`}
          />
          <div className="min-w-0 space-y-2">
            <h1 className="text-xl font-semibold text-foreground sm:text-2xl">
              {header.displayName}
            </h1>
            <div
              className="inline-flex items-center rounded-md border-2 border-foreground bg-background px-3 py-1.5 font-mono text-base font-bold tracking-[0.2em] text-foreground uppercase shadow-sm"
              aria-label={`Placa ${header.plate}`}
            >
              {header.plate}
            </div>
          </div>
        </div>

        {/* Right: status + meta grid (same light style as before) */}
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

          <dl className="grid grid-cols-2 gap-x-6 gap-y-3 sm:grid-cols-3 lg:grid-cols-5">
            {meta.map((item) => {
              const Icon = item.icon;
              return (
                <div key={item.label} className="min-w-0">
                  <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                    {item.label}
                  </dt>
                  <dd className="mt-0.5 flex items-center gap-1.5 text-sm font-medium text-foreground">
                    {Icon ? (
                      <Icon
                        className="size-3.5 shrink-0 text-muted-foreground"
                        aria-hidden
                      />
                    ) : null}
                    <span className="truncate">{item.value}</span>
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
