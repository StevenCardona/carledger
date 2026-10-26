import type { JSX } from "react";

import { MoneyText } from "@/shared/components/money-text";
import { cn } from "@/lib/utils";

export interface IEfficiencyMetricsCardProps {
  costPerKm: number | null;
  consumptionKmPerGallon: number | null;
  currency: string;
  className?: string;
}

/**
 * Split KPI card: cost per km and fuel efficiency side by side.
 */
export function EfficiencyMetricsCard({
  costPerKm,
  consumptionKmPerGallon,
  currency,
  className,
}: IEfficiencyMetricsCardProps): JSX.Element {
  return (
    <article
      className={cn(
        "rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60",
        className,
      )}
    >
      <div className="grid h-full grid-cols-2 gap-4">
        <div className="min-w-0 border-r border-border/60 pr-4">
          <p className="text-sm font-medium text-muted-foreground">
            Costo por km
          </p>
          <div className="mt-3 text-xl font-bold tracking-tight text-foreground sm:text-2xl">
            {costPerKm == null ? (
              <span className="text-muted-foreground">—</span>
            ) : (
              <MoneyText amount={costPerKm} currency={currency} />
            )}
          </div>
          {costPerKm == null ? (
            <p className="mt-2 text-xs text-muted-foreground">
              Sin km en el mes
            </p>
          ) : null}
        </div>

        <div className="min-w-0 pl-1">
          <p className="text-sm font-medium text-muted-foreground">
            Km por galón
          </p>
          <div className="mt-3 text-xl font-bold tracking-tight text-foreground sm:text-2xl">
            {consumptionKmPerGallon == null ? (
              <span className="text-muted-foreground">—</span>
            ) : (
              <span>
                {consumptionKmPerGallon.toLocaleString("es-CO", {
                  maximumFractionDigits: 1,
                })}{" "}
                <span className="text-sm font-semibold text-muted-foreground">
                  km/gal
                </span>
              </span>
            )}
          </div>
          <p className="mt-2 text-xs text-muted-foreground">
            {consumptionKmPerGallon == null
              ? "Faltan dos tanques llenos"
              : "Último par de llenados"}
          </p>
        </div>
      </div>
    </article>
  );
}
