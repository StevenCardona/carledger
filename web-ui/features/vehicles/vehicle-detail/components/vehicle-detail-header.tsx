import type { JSX } from "react";
import type { LucideIcon } from "lucide-react";
import {
  BadgeCheck,
  Droplets,
  Gauge,
  MoreHorizontal,
  Palette,
  Pencil,
  Route,
} from "lucide-react";
import Link from "next/link";

import type { IVehicleDetailHeader } from "@/features/vehicles/shared/types/vehicle-detail";
import { StatusBadge } from "@/shared/components/status-badge";
import { Button } from "@/shared/components/ui/button";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";

export interface IVehicleDetailHeaderProps {
  header: IVehicleDetailHeader;
  editHref: string;
  onUpdateOdometer: () => void;
  onRemove: () => void;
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
 * Vehicle detail header: photo, identity, kilometraje, edit + ⋯ menu.
 */
export function VehicleDetailHeader({
  header,
  editHref,
  onUpdateOdometer,
  onRemove,
}: IVehicleDetailHeaderProps): JSX.Element {
  const odometerLabel = `${new Intl.NumberFormat("es-CO").format(header.currentOdometer)} km`;
  const colorLabel = header.color?.trim() || "—";

  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <div className="flex flex-col gap-4 lg:flex-row lg:items-center lg:gap-6">
        <div className="flex min-w-0 shrink-0 items-center gap-3">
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
            <p className="text-sm text-muted-foreground">
              {header.modelYear} · {header.fuelTypeLabel} · {header.activityLabel}
            </p>
          </div>
        </div>

        <dl className="grid min-w-0 flex-1 grid-cols-2 gap-x-6 gap-y-3 sm:grid-cols-3">
          <MetaCell label="Año" value={String(header.modelYear)} />
          <MetaCell
            label="Combustible"
            value={header.fuelTypeLabel}
            icon={Droplets}
          />
          <div className="min-w-0">
            <MetaCell
              label="Kilometraje"
              value={odometerLabel}
              icon={Gauge}
            />
            <Button
              type="button"
              variant="link"
              className="mt-1 h-auto min-h-11 px-0 text-sm"
              onClick={onUpdateOdometer}
            >
              Actualizar kilometraje
            </Button>
          </div>
          <MetaCell label="Uso" value={header.activityLabel} icon={Route} />
          <MetaCell label="Color" value={colorLabel} icon={Palette} />
        </dl>

        <div className="flex shrink-0 flex-row gap-1.5 self-start lg:flex-col lg:self-center">
          <Button
            asChild
            size="sm"
            variant="outline"
            className="min-h-11 gap-1 border-primary text-primary hover:bg-primary/10 hover:text-primary"
          >
            <Link href={editHref}>
              <Pencil className="size-3.5" aria-hidden />
              Editar
            </Link>
          </Button>
          <details className="relative">
            <summary className="flex min-h-11 cursor-pointer list-none items-center justify-center rounded-md border border-border px-3 text-sm font-medium hover:bg-muted [&::-webkit-details-marker]:hidden">
              <MoreHorizontal className="size-4" aria-hidden />
              <span className="sr-only">Más acciones</span>
            </summary>
            <div className="absolute right-0 z-20 mt-1 min-w-[12rem] rounded-xl bg-surface-card p-1 shadow-md ring-1 ring-border">
              <button
                type="button"
                className="flex w-full min-h-11 items-center rounded-lg px-3 text-left text-sm hover:bg-muted"
                onClick={onRemove}
              >
                Quitar vehículo
              </button>
            </div>
          </details>
        </div>
      </div>
    </section>
  );
}
