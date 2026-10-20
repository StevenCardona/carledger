import type { JSX } from "react";
import Link from "next/link";
import {
  AlertTriangle,
  Banknote,
  Plus,
  RefreshCw,
  TrendingUp,
  Wallet,
} from "lucide-react";

import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import type { VehicleListSortValue } from "@/features/vehicles/vehicle-list/types/vehicle-list";
import { AddVehicleCard } from "@/shared/components/add-vehicle-card";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { PageHeader } from "@/shared/components/page-header";
import { VehicleSummaryCard } from "@/shared/components/vehicle-summary-card";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";

export type VehicleListStatus =
  | "loading"
  | "success"
  | "empty"
  | "error_retry"
  | "error";

export interface IVehicleFilterChip {
  id: string;
  label: string;
  count: number;
}

export interface IVehicleListViewProps {
  status: VehicleListStatus;
  vehicles: readonly IVehicleListItem[];
  filterOptions: readonly IVehicleFilterChip[];
  selectedFilter: string;
  onFilterChange: (id: string) => void;
  sortValue: VehicleListSortValue;
  onSortChange: (value: VehicleListSortValue) => void;
  totals: {
    expenses: number;
    incomes: number;
    profit: number;
    expiringDocuments: number;
  };
  onRetry: () => void;
  errorMessage?: string;
}

function VehicleGridSkeleton(): JSX.Element {
  return (
    <div className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-28 rounded-2xl" />
        ))}
      </div>
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        {Array.from({ length: 3 }).map((_, index) => (
          <Skeleton key={index} className="h-80 rounded-2xl" />
        ))}
      </div>
    </div>
  );
}

/**
 * Presentational vehicles home: KPIs, chips, cards, empty and error states.
 */
export function VehicleListView({
  status,
  vehicles,
  filterOptions,
  selectedFilter,
  onFilterChange,
  sortValue,
  onSortChange,
  totals,
  onRetry,
  errorMessage,
}: IVehicleListViewProps): JSX.Element {
  const addHref = `${APP_ROUTES.vehicles}/new`;
  const profitTone = totals.profit >= 0 ? "success" : "destructive";

  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <PageHeader
        title="Mis vehículos"
        description="Controla gastos, ingresos y vencimientos de tu flota en un solo lugar."
        actions={
          <Button asChild size="lg" className="gap-1.5">
            <Link href={addHref}>
              <Plus className="size-4" aria-hidden />
              Agregar vehículo
            </Link>
          </Button>
        }
      />

      {status === "loading" ? <VehicleGridSkeleton /> : null}

      {status === "error_retry" || status === "error" ? (
        <div className="flex flex-col items-center justify-center gap-4 rounded-2xl bg-surface-card px-6 py-16 text-center shadow-sm ring-1 ring-border/60">
          <AlertTriangle className="size-10 text-destructive" aria-hidden />
          <div className="space-y-1">
            <p className="text-lg font-semibold text-foreground">
              No pudimos cargar tus vehículos
            </p>
            <p className="text-sm text-muted-foreground">
              {errorMessage ??
                (status === "error_retry"
                  ? "Reintentando automáticamente…"
                  : "Revisa tu conexión e inténtalo de nuevo.")}
            </p>
          </div>
          {status === "error" ? (
            <Button type="button" variant="outline" onClick={onRetry} className="gap-1.5">
              <RefreshCw className="size-4" aria-hidden />
              Recargar
            </Button>
          ) : null}
        </div>
      ) : null}

      {status === "empty" ? (
        <div className="space-y-6">
          <div className="rounded-2xl bg-surface-card px-6 py-10 text-center shadow-sm ring-1 ring-border/60">
            <p className="text-lg font-semibold text-foreground">
              Aún no tienes vehículos
            </p>
            <p className="mt-1 text-sm text-muted-foreground">
              Agrega el primero para empezar a registrar gastos, tanqueos e
              ingresos.
            </p>
          </div>
          <div className="mx-auto max-w-sm">
            <AddVehicleCard href={addHref} />
          </div>
        </div>
      ) : null}

      {status === "success" ? (
        <>
          <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
            <MetricCard
              label="Gastos del mes"
              icon={Wallet}
              amount={totals.expenses}
              footer="Suma de la flota (mes en curso)"
            />
            <MetricCard
              label="Ingresos del mes"
              icon={Banknote}
              amount={totals.incomes}
              footer="Suma de la flota (mes en curso)"
            />
            <MetricCard
              label="Utilidad neta"
              icon={TrendingUp}
              amount={totals.profit}
              tone={profitTone}
              footer="Ingresos − gastos del mes"
            />
            <MetricCard
              label="Vencimientos"
              value={
                <span className="text-foreground">
                  {totals.expiringDocuments}
                </span>
              }
              footer={
                totals.expiringDocuments === 1
                  ? "recordatorio próximo"
                  : "recordatorios próximos"
              }
            />
          </div>

          <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <FilterChips
              options={filterOptions}
              value={selectedFilter}
              onChange={onFilterChange}
              ariaLabel="Filtrar por tipo de vehículo"
            />
            <label className="flex items-center gap-2 text-sm text-muted-foreground">
              <span className="sr-only">Ordenar</span>
              <select
                className="h-9 rounded-lg border border-border bg-surface-card px-3 text-sm text-foreground"
                value={sortValue}
                onChange={(event) =>
                  onSortChange(event.target.value as VehicleListSortValue)
                }
              >
                <option value="profit_desc">Mayor utilidad</option>
                <option value="profit_asc">Menor utilidad</option>
              </select>
            </label>
          </div>

          <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
            {vehicles.map((vehicle) => (
              <VehicleSummaryCard
                key={vehicle.id}
                href={`${APP_ROUTES.vehicles}/${vehicle.id}`}
                plate={vehicle.plate}
                classLabel={vehicle.classLabel}
                title={`${vehicle.makeName} ${vehicle.modelName} · ${vehicle.modelYear}`}
                modelLabel={
                  vehicle.trimName
                    ? `Versión ${vehicle.trimName}`
                    : `Modelo ${vehicle.modelName}`
                }
                activityLabel={vehicle.activityLabel}
                statusLabel={vehicle.statusLabel}
                statusTone={vehicle.statusTone}
                color={vehicle.color}
                fuelTypeLabel={vehicle.fuelTypeLabel}
                monthExpense={vehicle.monthExpense}
                monthProfit={vehicle.monthProfit}
                currency={vehicle.currency}
                currentOdometer={vehicle.currentOdometer}
                photoUrl={vehicle.photoUrl}
              />
            ))}
            <AddVehicleCard href={addHref} />
          </div>
        </>
      ) : null}
    </div>
  );
}
