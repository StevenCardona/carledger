import type { JSX } from "react";
import { BadgeCheck, Droplets, Gauge, Palette, Route } from "lucide-react";

import type { IVehicleDetailHeader } from "@/features/vehicles/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";

export interface IVehicleDetailHeaderProps {
  header: IVehicleDetailHeader;
}

/**
 * Vehicle identity + essential fiche: photo, name, plate badge, meta grid.
 */
export function VehicleDetailHeader({
  header,
}: IVehicleDetailHeaderProps): JSX.Element {
  const meta = [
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
  ] as const;

  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <div className="flex flex-col gap-5 lg:flex-row lg:items-start lg:justify-between">
        <div className="flex min-w-0 flex-1 gap-4">
          <VehiclePhoto
            className="size-20 shrink-0 rounded-xl sm:size-24"
            iconClassName="size-8"
            label={`Foto de ${header.displayName}`}
          />
          <div className="min-w-0 space-y-3">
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
              className="inline-flex items-center rounded-md border-2 border-foreground bg-background px-3 py-1.5 font-mono text-base font-bold tracking-[0.2em] text-foreground uppercase shadow-sm"
              aria-label={`Placa ${header.plate}`}
            >
              {header.plate}
            </div>

            <dl className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
              {meta.map((item) => {
                const Icon = "icon" in item ? item.icon : null;
                return (
                  <div key={item.label} className="min-w-0">
                    <dt className="text-[11px] font-semibold tracking-wide text-muted-foreground uppercase">
                      {item.label}
                    </dt>
                    <dd className="mt-0.5 flex items-center gap-1.5 text-sm font-medium text-foreground">
                      {Icon ? (
                        <Icon className="size-3.5 shrink-0 text-muted-foreground" aria-hidden />
                      ) : null}
                      <span className="truncate">{item.value}</span>
                    </dd>
                  </div>
                );
              })}
            </dl>
          </div>
        </div>
      </div>
    </section>
  );
}
