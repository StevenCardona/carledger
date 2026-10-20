"use client";

import type { JSX } from "react";
import {
  Banknote,
  Droplets,
  Fuel,
  Gauge,
  TrendingDown,
  TrendingUp,
  Wallet,
} from "lucide-react";

import type { IVehicleExpenseApiItem } from "@/features/vehicles/types/vehicle-expense";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/types/vehicle-income";
import type { IVehicleListItem } from "@/features/vehicles/types/vehicle-list-item";
import type { IVehicleSummaryApiItem } from "@/features/vehicles/types/vehicle-summary";
import type { ReportPeriodMode } from "@/features/vehicles/reports/lib/colombia-period";
import { CategoryBarChart } from "@/shared/components/category-bar-chart";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { PageHeader } from "@/shared/components/page-header";
import { TransactionRow } from "@/shared/components/transaction-row";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formatMoneyAmount } from "@/shared/components/money-text";
import type {
  ICategoryBarMonth,
} from "@/shared/components/category-bar-chart";

export type VehicleReportsStatus =
  | "loading"
  | "empty_vehicles"
  | "empty_period"
  | "error_retry"
  | "error"
  | "success";

export interface IVehicleReportsViewProps {
  status: VehicleReportsStatus;
  vehicles: readonly IVehicleListItem[];
  selectedVehicleId: string | null;
  onVehicleChange: (vehicleId: string) => void;
  periodMode: ReportPeriodMode;
  onPeriodModeChange: (mode: ReportPeriodMode) => void;
  year: number;
  month: number;
  onYearChange: (year: number) => void;
  onMonthChange: (month: number) => void;
  periodLabel: string;
  yearOptions: readonly number[];
  summary: IVehicleSummaryApiItem | null;
  expenses: readonly IVehicleExpenseApiItem[];
  incomes: readonly IVehicleIncomeApiItem[];
  categoryMonths: readonly ICategoryBarMonth[];
  categoryLegend: readonly {
    id: string;
    label: string;
    colorClass: string;
  }[];
  onRetry: () => void;
}

function formatDateLabel(isoDate: string): string {
  const [year, month, day] = isoDate.split("-").map(Number);
  if (!year || !month || !day) {
    return isoDate;
  }
  return new Intl.DateTimeFormat("es-CO", {
    day: "numeric",
    month: "short",
    year: "numeric",
    timeZone: "UTC",
  }).format(new Date(Date.UTC(year, month - 1, day)));
}

function formatKm(value: number | null | undefined): string {
  if (value === null || value === undefined) {
    return "—";
  }
  return `${new Intl.NumberFormat("es-CO").format(value)} km`;
}

function formatConsumption(value: number | null | undefined): string {
  if (value === null || value === undefined) {
    return "—";
  }
  return `${new Intl.NumberFormat("es-CO", {
    minimumFractionDigits: 1,
    maximumFractionDigits: 1,
  }).format(value)} km/gal`;
}

function formatCostPerKm(
  value: number | null | undefined,
  currency: string,
): string {
  if (value === null || value === undefined) {
    return "—";
  }
  return `${formatMoneyAmount(value, currency)} / km`;
}

const MONTH_OPTIONS = Array.from({ length: 12 }, (_, index) => {
  const month = index + 1;
  const label = new Intl.DateTimeFormat("es-CO", {
    month: "long",
    timeZone: "UTC",
  }).format(new Date(Date.UTC(2020, index, 1)));
  return {
    value: month,
    label: label.charAt(0).toUpperCase() + label.slice(1),
  };
});

/**
 * Reports screen view: selectors, KPI cards, category chart, period lists.
 */
export function VehicleReportsView({
  status,
  vehicles,
  selectedVehicleId,
  onVehicleChange,
  periodMode,
  onPeriodModeChange,
  year,
  month,
  onYearChange,
  onMonthChange,
  periodLabel,
  yearOptions,
  summary,
  expenses,
  incomes,
  categoryMonths,
  categoryLegend,
  onRetry,
}: IVehicleReportsViewProps): JSX.Element {
  const currency = summary?.currency ?? "COP";
  const profit = summary?.profit ?? 0;

  return (
    <div className="mx-auto w-full max-w-5xl space-y-6">
      <PageHeader
        title="Reportes"
        description="Resumen mensual o anual por vehículo: utilidad, costo por km, consumo y desglose."
      />

      {status === "loading" ? (
        <div className="space-y-4">
          <Skeleton className="h-12 w-full rounded-xl" />
          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
            <Skeleton className="h-28 rounded-2xl" />
            <Skeleton className="h-28 rounded-2xl" />
            <Skeleton className="h-28 rounded-2xl" />
          </div>
          <Skeleton className="h-48 rounded-2xl" />
        </div>
      ) : null}

      {status === "empty_vehicles" ? (
        <section className="rounded-2xl bg-surface-card p-6 text-center shadow-sm ring-1 ring-border/60">
          <p className="text-base font-medium text-foreground">
            Aún no tienes vehículos
          </p>
          <p className="mt-1 text-sm text-muted-foreground">
            Registra un vehículo para ver reportes de gastos e ingresos.
          </p>
        </section>
      ) : null}

      {status === "error_retry" || status === "error" ? (
        <section className="rounded-2xl bg-surface-card p-6 text-center shadow-sm ring-1 ring-border/60">
          <p className="text-base font-medium text-foreground">
            No se pudo cargar el reporte
          </p>
          <p className="mt-1 text-sm text-muted-foreground">
            Revisa tu conexión e inténtalo de nuevo.
          </p>
          {status === "error_retry" ? (
            <Button className="mt-4" type="button" onClick={onRetry}>
              Reintentar
            </Button>
          ) : null}
        </section>
      ) : null}

      {status === "success" || status === "empty_period" ? (
        <>
          <section className="space-y-4 rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
            <div className="grid gap-3 sm:grid-cols-2">
              <label className="block space-y-1.5 text-sm">
                <span className="font-medium text-foreground">Vehículo</span>
                <select
                  className="flex h-11 w-full rounded-xl border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:ring-2 focus-visible:ring-ring"
                  value={selectedVehicleId ?? ""}
                  onChange={(event) => onVehicleChange(event.target.value)}
                >
                  {vehicles.map((vehicle) => (
                    <option key={vehicle.id} value={vehicle.id}>
                      {vehicle.displayName} · {vehicle.plate}
                    </option>
                  ))}
                </select>
              </label>

              <div className="space-y-1.5">
                <p className="text-sm font-medium text-foreground">Periodo</p>
                <FilterChips
                  ariaLabel="Tipo de periodo"
                  value={periodMode}
                  onChange={(id) =>
                    onPeriodModeChange(id as ReportPeriodMode)
                  }
                  options={[
                    { id: "month", label: "Mes" },
                    { id: "year", label: "Año" },
                  ]}
                />
              </div>
            </div>

            <div className="grid gap-3 sm:grid-cols-2">
              <label className="block space-y-1.5 text-sm">
                <span className="font-medium text-foreground">Año</span>
                <select
                  className="flex h-11 w-full rounded-xl border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:ring-2 focus-visible:ring-ring"
                  value={year}
                  onChange={(event) =>
                    onYearChange(Number(event.target.value))
                  }
                >
                  {yearOptions.map((optionYear) => (
                    <option key={optionYear} value={optionYear}>
                      {optionYear}
                    </option>
                  ))}
                </select>
              </label>

              {periodMode === "month" ? (
                <label className="block space-y-1.5 text-sm">
                  <span className="font-medium text-foreground">Mes</span>
                  <select
                    className="flex h-11 w-full rounded-xl border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:ring-2 focus-visible:ring-ring"
                    value={month}
                    onChange={(event) =>
                      onMonthChange(Number(event.target.value))
                    }
                  >
                    {MONTH_OPTIONS.map((option) => (
                      <option key={option.value} value={option.value}>
                        {option.label}
                      </option>
                    ))}
                  </select>
                </label>
              ) : null}
            </div>
          </section>

          {status === "empty_period" ? (
            <section className="rounded-2xl bg-surface-card p-6 text-center shadow-sm ring-1 ring-border/60">
              <p className="text-base font-medium text-foreground">
                Sin movimientos en {periodLabel}
              </p>
              <p className="mt-1 text-sm text-muted-foreground">
                No hay gastos ni ingresos registrados en este periodo.
              </p>
            </section>
          ) : null}

          {status === "success" && summary ? (
            <>
              <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
                <MetricCard
                  label="Gastos"
                  icon={TrendingDown}
                  amount={summary.totalExpenses}
                  currency={currency}
                  tone="destructive"
                />
                <MetricCard
                  label="Ingresos"
                  icon={TrendingUp}
                  amount={summary.totalIncomes}
                  currency={currency}
                  tone="success"
                />
                <MetricCard
                  label="Utilidad"
                  icon={Wallet}
                  amount={summary.profit}
                  currency={currency}
                  tone={profit >= 0 ? "success" : "destructive"}
                />
                <MetricCard
                  label="Costo por km"
                  icon={Gauge}
                  value={formatCostPerKm(summary.costPerKm, currency)}
                />
                <MetricCard
                  label="Consumo real"
                  icon={Fuel}
                  value={formatConsumption(
                    summary.fuelConsumptionKmPerGallon,
                  )}
                />
                <MetricCard
                  label="Km recorridos"
                  icon={Droplets}
                  value={formatKm(summary.kmDriven)}
                />
              </div>

              <CategoryBarChart
                title={`Gastos por categoría · ${periodLabel}`}
                months={categoryMonths}
                legend={categoryLegend}
              />

              <div className="grid gap-4 lg:grid-cols-2">
                <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                  <h2 className="text-base font-semibold text-foreground">
                    Gastos del periodo
                  </h2>
                  {expenses.length === 0 ? (
                    <p className="mt-4 text-sm text-muted-foreground">
                      Sin gastos en este periodo.
                    </p>
                  ) : (
                    <div className="mt-3 divide-y divide-border/60">
                      {expenses.map((expense) => (
                        <TransactionRow
                          key={expense.id}
                          title={expense.categoryName}
                          subtitle={expense.description ?? undefined}
                          icon={Banknote}
                          amount={expense.amount}
                          currency={expense.currency}
                          dateLabel={formatDateLabel(expense.date)}
                        />
                      ))}
                    </div>
                  )}
                </section>

                <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                  <h2 className="text-base font-semibold text-foreground">
                    Ingresos del periodo
                  </h2>
                  {incomes.length === 0 ? (
                    <p className="mt-4 text-sm text-muted-foreground">
                      Sin ingresos en este periodo.
                    </p>
                  ) : (
                    <div className="mt-3 divide-y divide-border/60">
                      {incomes.map((income) => (
                        <TransactionRow
                          key={income.id}
                          title={income.description || "Ingreso"}
                          subtitle={income.period}
                          icon={TrendingUp}
                          amount={income.amount}
                          currency={income.currency}
                          dateLabel={formatDateLabel(income.date)}
                        />
                      ))}
                    </div>
                  )}
                </section>
              </div>
            </>
          ) : null}
        </>
      ) : null}
    </div>
  );
}
