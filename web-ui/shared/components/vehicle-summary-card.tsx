import type { JSX } from "react";
import Link from "next/link";
import { Droplets, Gauge, Palette } from "lucide-react";

import { MoneyText } from "@/shared/components/money-text";
import {
  StatusBadge,
  type StatusBadgeTone,
} from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";
import { cn } from "@/lib/utils";

export type VehicleStatusTone = StatusBadgeTone;

export interface IVehicleSummaryCardProps {
  href: string;
  plate: string;
  classLabel: string;
  title: string;
  modelLabel?: string;
  activityLabel?: string;
  statusLabel?: string;
  statusTone?: VehicleStatusTone;
  color?: string | null;
  fuelTypeLabel?: string | null;
  monthExpense: number | null;
  monthProfit: number | null;
  currency?: string;
  currentOdometer?: number | null;
  photoUrl?: string | null;
  className?: string;
}

/**
 * Vehicle card for list grids: entire card navigates to detail.
 */
export function VehicleSummaryCard({
  href,
  plate,
  classLabel,
  title,
  modelLabel,
  activityLabel,
  statusLabel,
  statusTone = "success",
  color,
  fuelTypeLabel,
  monthExpense,
  monthProfit,
  currency = "COP",
  currentOdometer,
  photoUrl,
  className,
}: IVehicleSummaryCardProps): JSX.Element {
  const profitTone =
    monthProfit === null || monthProfit === undefined
      ? "muted"
      : monthProfit >= 0
        ? "success"
        : "destructive";

  const colorLabel = color?.trim() || null;

  return (
    <article
      className={cn(
        "group relative flex flex-col overflow-hidden rounded-2xl bg-surface-card shadow-sm ring-1 ring-border/60 transition-shadow hover:ring-primary/40 focus-within:ring-2 focus-within:ring-ring",
        className,
      )}
    >
      <Link
        href={href}
        className="absolute inset-0 z-0"
        aria-label={`Ver detalle de ${title}`}
      />
      <div className="pointer-events-none relative z-10 flex flex-1 flex-col">
        <div className="relative aspect-[16/10]">
          <VehiclePhoto
            className="h-full w-full"
            iconClassName="size-12"
            src={photoUrl}
            label={`Foto de ${title}`}
          />
          {activityLabel ? (
            <span className="absolute top-3 left-3 rounded-full bg-foreground/80 px-2.5 py-1 text-xs font-medium text-background">
              {activityLabel}
            </span>
          ) : null}
          <span className="absolute top-3 right-3 rounded-full bg-surface-card/95 px-2.5 py-1 text-xs font-semibold tracking-wide text-foreground ring-1 ring-border">
            {plate}
          </span>
        </div>

        <div className="flex flex-1 flex-col gap-3 p-4">
          <div>
            <p className="text-xs font-semibold tracking-wide text-muted-foreground uppercase">
              {classLabel}
            </p>
            <div className="mt-0.5 flex items-start justify-between gap-2">
              <div className="min-w-0">
                <h2 className="text-lg leading-7 font-semibold text-foreground group-hover:text-primary">
                  {title}
                </h2>
                {modelLabel ? (
                  <p className="mt-0.5 text-sm text-muted-foreground">
                    {modelLabel}
                  </p>
                ) : null}
              </div>
              {statusLabel ? (
                <StatusBadge
                  tone={statusTone}
                  className="shrink-0 rounded-lg px-3 py-2 text-sm font-medium"
                >
                  {statusLabel}
                </StatusBadge>
              ) : null}
            </div>
          </div>

          <div className="grid grid-cols-2 gap-3">
            <div>
              <p className="text-xs text-muted-foreground">Gasto mes</p>
              <MoneyText
                amount={monthExpense}
                currency={currency}
                className="text-base font-semibold"
              />
            </div>
            <div>
              <p className="text-xs text-muted-foreground">Utilidad mes</p>
              <MoneyText
                amount={monthProfit}
                currency={currency}
                tone={profitTone}
                className="text-base font-semibold"
              />
            </div>
          </div>

          <div className="flex flex-wrap gap-x-4 gap-y-2 text-sm text-muted-foreground">
            {currentOdometer != null ? (
              <span className="inline-flex items-center gap-1.5">
                <Gauge className="size-3.5" aria-hidden />
                {new Intl.NumberFormat("es-CO").format(currentOdometer)} km
              </span>
            ) : null}
            {fuelTypeLabel ? (
              <span className="inline-flex items-center gap-1.5">
                <Droplets className="size-3.5" aria-hidden />
                {fuelTypeLabel}
              </span>
            ) : null}
            {colorLabel ? (
              <span className="inline-flex items-center gap-1.5">
                <Palette className="size-3.5" aria-hidden />
                {colorLabel}
              </span>
            ) : null}
          </div>

          <div className="mt-auto border-t border-border pt-3">
            <span className="text-sm font-semibold text-primary">
              Ver detalle y gastos
            </span>
          </div>
        </div>
      </div>
    </article>
  );
}
