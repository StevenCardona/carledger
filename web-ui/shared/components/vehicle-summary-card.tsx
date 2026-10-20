import type { JSX } from "react";
import Link from "next/link";
import { Droplets, Gauge } from "lucide-react";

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
  activityLabel?: string;
  statusLabel?: string;
  statusTone?: VehicleStatusTone;
  monthExpense: number | null;
  monthProfit: number | null;
  currency?: string;
  currentOdometer?: number | null;
  consumptionKmPerLiter?: number | null;
  className?: string;
}

/**
 * Vehicle card for list grids: photo placeholder, plate, metrics, detail link.
 */
export function VehicleSummaryCard({
  href,
  plate,
  classLabel,
  title,
  activityLabel,
  statusLabel,
  statusTone = "success",
  monthExpense,
  monthProfit,
  currency = "COP",
  currentOdometer,
  consumptionKmPerLiter,
  className,
}: IVehicleSummaryCardProps): JSX.Element {
  const profitTone =
    monthProfit === null || monthProfit === undefined
      ? "muted"
      : monthProfit >= 0
        ? "success"
        : "destructive";

  return (
    <article
      className={cn(
        "flex flex-col overflow-hidden rounded-2xl bg-surface-card shadow-sm ring-1 ring-border/60",
        className,
      )}
    >
      <div className="relative aspect-[16/10]">
        <VehiclePhoto className="h-full w-full" iconClassName="size-12" />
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
            <h2 className="min-w-0 text-lg leading-7 font-semibold text-foreground">
              <Link href={href} className="hover:text-primary">
                {title}
              </Link>
            </h2>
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

        {(currentOdometer != null || consumptionKmPerLiter != null) && (
          <div className="flex flex-wrap gap-4 text-sm text-muted-foreground">
            {currentOdometer != null ? (
              <span className="inline-flex items-center gap-1.5">
                <Gauge className="size-3.5" aria-hidden />
                {new Intl.NumberFormat("es-CO").format(currentOdometer)} km
              </span>
            ) : null}
            {consumptionKmPerLiter != null ? (
              <span className="inline-flex items-center gap-1.5">
                <Droplets className="size-3.5" aria-hidden />
                {consumptionKmPerLiter.toLocaleString("es-CO", {
                  maximumFractionDigits: 1,
                })}{" "}
                km/l
              </span>
            ) : null}
          </div>
        )}

        <div className="mt-auto border-t border-border pt-3">
          <Link
            href={href}
            className="text-sm font-semibold text-primary hover:underline"
          >
            Ver detalle y gastos
          </Link>
        </div>
      </div>
    </article>
  );
}
