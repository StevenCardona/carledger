import type { JSX } from "react";
import Link from "next/link";
import { Banknote, Plus, TrendingUp, Wallet } from "lucide-react";

import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import type { VehicleListSortValue } from "@/features/vehicles/vehicle-list/types/vehicle-list";
import { AddVehicleCard } from "@/shared/components/add-vehicle-card";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { PageHeader } from "@/shared/components/page-header";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { SearchableSelect } from "@/shared/components/searchable-select";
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
          <>
            <Button asChild variant="outline" size="lg">
              <Link href={APP_ROUTES.fleets}>Agrupar en flota</Link>
            </Button>
            <Button asChild size="lg" className="gap-1.5">
              <Link href={addHref}>
                <Plus className="size-4" aria-hidden />
                Agregar vehículo
              </Link>
            </Button>
          </>
        }
      />

      {status === "loading" ? <VehicleGridSkeleton /> : null}

      {status === "error_retry" || status === "error" ? (
        <QueryErrorState
          title="No pudimos cargar tus vehículos"
          message={
            errorMessage ??
            (status === "error_retry"
              ? "Reintentando automáticamente…"
              : "Revisa tu conexión e inténtalo de nuevo.")
          }
          onRetry={onRetry}
          isRetrying={status === "error_retry"}
        />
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
              label={totals.profit >= 0 ? "Ganancia" : "Pérdida"}
              icon={TrendingUp}
              amount={totals.profit}
              tone={profitTone}
              footer="Resultado del mes (flota)"
            />
            <MetricCard
              label="Pendientes"
              value={
                <span className="text-foreground">
                  {totals.expiringDocuments}
                </span>
              }
              footer={
                totals.expiringDocuments === 1
                  ? "pendiente próximo"
                  : "pendientes próximos"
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
            <label className="flex w-full min-w-[11rem] flex-col gap-1 text-sm text-muted-foreground sm:w-56">
              <span className="sr-only">Ordenar</span>
              <SearchableSelect
                options={[
                  { id: "profit_desc", label: "Mayor resultado" },
                  { id: "profit_asc", label: "Menor resultado" },
                ]}
                value={sortValue}
                placeholder="Ordenar"
                onChange={(next) =>
                  onSortChange(next as VehicleListSortValue)
                }
              />
            </label>
          </div>

          <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
            {vehicles.map((vehicle) => (
              <VehicleSummaryCard
                key={vehicle.id}
                href={`${APP_ROUTES.vehicles}/${vehicle.id}`}
                plate={vehicle.plate}
                classLabel={vehicle.classLabel}
                title={vehicle.displayName}
                modelYear={vehicle.modelYear}
                modelLabel={
                  vehicle.trimName
                    ? `Versión ${vehicle.trimName}`
                    : undefined
                }
                use={vehicle.use}
                useLabel={vehicle.useLabel}
                statusLabel={vehicle.statusLabel}
                statusTone={vehicle.statusTone}
                monthExpense={vehicle.monthExpense}
                monthResult={vehicle.monthResult}
                resultKind={vehicle.resultKind}
                currency={vehicle.currency}
                currentOdometer={vehicle.currentOdometer}
                nextPending={vehicle.nextPending}
                photoUrl={vehicle.photoUrl}
                roleBadge={vehicle.roleBadge}
              />
            ))}
            <AddVehicleCard href={addHref} />
          </div>
        </>
      ) : null}
    </div>
  );
}
