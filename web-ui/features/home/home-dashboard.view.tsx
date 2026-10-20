"use client";

import type { JSX } from "react";
import Link from "next/link";
import {
  Banknote,
  Fuel,
  Gauge,
  Route,
  TrendingDown,
  TrendingUp,
  Wallet,
} from "lucide-react";

import type { ICategoryShareRow } from "@/features/home/lib/category-breakdown";
import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import type { ReportPeriodMode } from "@/features/vehicles/shared/lib/colombia-period";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import type { IVehicleSummaryApiItem } from "@/features/vehicles/shared/types/vehicle-summary";
import {
  CategoryBarChart,
  type ICategoryBarMonth,
} from "@/shared/components/category-bar-chart";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { PageHeader } from "@/shared/components/page-header";
import {
  RemindersCard,
  type IReminderRow,
} from "@/shared/components/reminders-card";
import { TransactionRow } from "@/shared/components/transaction-row";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formatMoneyAmount } from "@/shared/components/money-text";
import { cn } from "@/lib/utils";
import { APP_ROUTES } from "@/shared/layout/navigation";
import { HOME_FLEET_SCOPE } from "@/features/home/constants/home-query-parsers";

export type HomeDashboardStatus =
  | "loading"
  | "empty_vehicles"
  | "empty_period"
  | "error_retry"
  | "error"
  | "success";

export interface IFleetVehicleRow {
  vehicleId: string;
  displayName: string;
  plate: string;
  totalExpenses: number;
  totalIncomes: number;
  profit: number;
  kmDriven: number;
  costPerKm: number | null;
  currency: string;
}

export interface IHomeDashboardViewProps {
  status: HomeDashboardStatus;
  vehicles: readonly IVehicleListItem[];
  selectedVehicleId: string;
  isFleet: boolean;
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
  expenseDeltaLabel: string | null;
  incomeDeltaLabel: string | null;
  profitDeltaLabel: string | null;
  fleetRows: readonly IFleetVehicleRow[];
  expenses: readonly IVehicleExpenseApiItem[];
  incomes: readonly IVehicleIncomeApiItem[];
  expenseVehicleLabel: (expense: IVehicleExpenseApiItem) => string | null;
  incomeVehicleLabel: (income: IVehicleIncomeApiItem) => string | null;
  categoryMonths: readonly ICategoryBarMonth[];
  categoryLegend: readonly {
    id: string;
    label: string;
    colorClass: string;
  }[];
  categoryShares: readonly ICategoryShareRow[];
  reminders: readonly IReminderRow[];
  onRetry: () => void;
}

const LIST_LIMIT = 15;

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

const selectClassName =
  "flex h-11 w-full rounded-xl border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:ring-2 focus-visible:ring-ring";

/**
 * Home dashboard: fleet/vehicle control of expenses, incomes, and obligations.
 */
export function HomeDashboardView({
  status,
  vehicles,
  selectedVehicleId,
  isFleet,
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
  expenseDeltaLabel,
  incomeDeltaLabel,
  profitDeltaLabel,
  fleetRows,
  expenses,
  incomes,
  expenseVehicleLabel,
  incomeVehicleLabel,
  categoryMonths,
  categoryLegend,
  categoryShares,
  reminders,
  onRetry,
}: IHomeDashboardViewProps): JSX.Element {
  const currency = summary?.currency ?? "COP";
  const profit = summary?.profit ?? 0;
  const totalExpenses = summary?.totalExpenses ?? 0;
  const totalIncomes = summary?.totalIncomes ?? 0;
  const expenseShare =
    totalExpenses + totalIncomes > 0
      ? Math.round((totalExpenses / (totalExpenses + totalIncomes)) * 100)
      : 0;
  const incomeShare = 100 - expenseShare;

  const topExpenses = expenses.slice(0, LIST_LIMIT);
  const topIncomes = incomes.slice(0, LIST_LIMIT);
  const extraExpenses = Math.max(0, expenses.length - LIST_LIMIT);
  const extraIncomes = Math.max(0, incomes.length - LIST_LIMIT);

  return (
    <div className="mx-auto w-full max-w-7xl space-y-6">
      <PageHeader
        title="Inicio"
        description="Control de gastos, ingresos, utilidad y vencimientos de tu flota o de un vehículo."
      />

      {status === "loading" ? (
        <div className="space-y-4">
          <Skeleton className="h-14 w-full rounded-xl" />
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
            Registra el primero para ver el resumen de control.
          </p>
          <Button asChild className="mt-4">
            <Link href={APP_ROUTES.vehicleNew}>Agregar vehículo</Link>
          </Button>
        </section>
      ) : null}

      {status === "error_retry" || status === "error" ? (
        <section className="rounded-2xl bg-surface-card p-6 text-center shadow-sm ring-1 ring-border/60">
          <p className="text-base font-medium text-foreground">
            No se pudo cargar el resumen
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
          <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
            <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-[minmax(0,1.6fr)_auto_minmax(0,0.7fr)_minmax(0,0.9fr)] lg:items-end">
              <label className="block space-y-1.5 text-sm">
                <span className="font-medium text-foreground">Ámbito</span>
                <select
                  className={selectClassName}
                  value={selectedVehicleId}
                  onChange={(event) => onVehicleChange(event.target.value)}
                >
                  <option value={HOME_FLEET_SCOPE}>Toda la flota</option>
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

              <label className="block space-y-1.5 text-sm">
                <span className="font-medium text-foreground">Año</span>
                <select
                  className={selectClassName}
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
                    className={selectClassName}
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
              ) : (
                <div className="hidden lg:block" aria-hidden />
              )}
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
              <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-3">
                <MetricCard
                  label="Gastos"
                  icon={TrendingDown}
                  amount={summary.totalExpenses}
                  currency={currency}
                  tone="destructive"
                  footer={expenseDeltaLabel}
                />
                <MetricCard
                  label="Ingresos"
                  icon={TrendingUp}
                  amount={summary.totalIncomes}
                  currency={currency}
                  tone="success"
                  footer={incomeDeltaLabel}
                />
                <MetricCard
                  label="Utilidad"
                  icon={Wallet}
                  amount={summary.profit}
                  currency={currency}
                  tone={profit >= 0 ? "success" : "destructive"}
                  footer={profitDeltaLabel}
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
                  icon={Route}
                  value={formatKm(summary.kmDriven)}
                />
              </div>

              {isFleet && fleetRows.length > 0 ? (
                <section className="overflow-hidden rounded-2xl bg-surface-card shadow-sm ring-1 ring-border/60">
                  <div className="border-b border-border px-4 py-3 sm:px-5">
                    <h2 className="text-base font-semibold text-foreground">
                      Comparativo por vehículo · {periodLabel}
                    </h2>
                    <p className="mt-0.5 text-sm text-muted-foreground">
                      Qué genera y qué gasta cada unidad de tu flota.
                    </p>
                  </div>
                  <div className="overflow-x-auto">
                    <table className="w-full min-w-[40rem] text-left text-sm">
                      <thead className="bg-muted/40 text-xs tracking-wide text-muted-foreground uppercase">
                        <tr>
                          <th className="px-4 py-3 font-semibold sm:px-5">
                            Vehículo
                          </th>
                          <th className="px-3 py-3 font-semibold">Gastos</th>
                          <th className="px-3 py-3 font-semibold">Ingresos</th>
                          <th className="px-3 py-3 font-semibold">Utilidad</th>
                          <th className="px-3 py-3 font-semibold">Km</th>
                          <th className="px-3 py-3 pr-4 font-semibold sm:pr-5">
                            $/km
                          </th>
                        </tr>
                      </thead>
                      <tbody className="divide-y divide-border/60">
                        {fleetRows.map((row) => (
                          <tr
                            key={row.vehicleId}
                            className="hover:bg-muted/30"
                          >
                            <td className="px-4 py-3 sm:px-5">
                              <button
                                type="button"
                                className="text-left font-medium text-foreground hover:text-primary"
                                onClick={() =>
                                  onVehicleChange(row.vehicleId)
                                }
                              >
                                {row.displayName}
                              </button>
                              <p className="text-xs text-muted-foreground">
                                {row.plate}
                              </p>
                            </td>
                            <td className="px-3 py-3 tabular-nums text-destructive">
                              {formatMoneyAmount(
                                row.totalExpenses,
                                row.currency,
                              )}
                            </td>
                            <td className="px-3 py-3 tabular-nums text-success">
                              {formatMoneyAmount(
                                row.totalIncomes,
                                row.currency,
                              )}
                            </td>
                            <td
                              className={cn(
                                "px-3 py-3 tabular-nums font-medium",
                                row.profit >= 0
                                  ? "text-success"
                                  : "text-destructive",
                              )}
                            >
                              {formatMoneyAmount(row.profit, row.currency)}
                            </td>
                            <td className="px-3 py-3 tabular-nums text-muted-foreground">
                              {formatKm(row.kmDriven)}
                            </td>
                            <td className="px-3 py-3 pr-4 tabular-nums text-muted-foreground sm:pr-5">
                              {formatCostPerKm(row.costPerKm, row.currency)}
                            </td>
                          </tr>
                        ))}
                      </tbody>
                    </table>
                  </div>
                </section>
              ) : null}

              <div className="grid gap-4 lg:grid-cols-[minmax(0,1.2fr)_minmax(0,1fr)]">
                <CategoryBarChart
                  title={
                    periodMode === "year"
                      ? `Gastos por mes · ${periodLabel}`
                      : `Gastos por categoría · ${periodLabel}`
                  }
                  months={categoryMonths}
                  legend={categoryLegend}
                  className="h-full"
                />

                <section className="space-y-4">
                  <div className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                    <h2 className="text-base font-semibold text-foreground">
                      Ingresos vs gastos
                    </h2>
                    <div className="mt-4 space-y-3">
                      <div>
                        <div className="mb-1 flex justify-between text-sm">
                          <span className="text-muted-foreground">Gastos</span>
                          <span className="font-medium text-destructive">
                            {formatMoneyAmount(totalExpenses, currency)}
                          </span>
                        </div>
                        <div className="h-3 overflow-hidden rounded-full bg-muted">
                          <div
                            className="h-full rounded-full bg-destructive/80"
                            style={{ width: `${expenseShare}%` }}
                          />
                        </div>
                      </div>
                      <div>
                        <div className="mb-1 flex justify-between text-sm">
                          <span className="text-muted-foreground">
                            Ingresos
                          </span>
                          <span className="font-medium text-success">
                            {formatMoneyAmount(totalIncomes, currency)}
                          </span>
                        </div>
                        <div className="h-3 overflow-hidden rounded-full bg-muted">
                          <div
                            className="h-full rounded-full bg-success"
                            style={{ width: `${incomeShare}%` }}
                          />
                        </div>
                      </div>
                      <p className="text-sm text-muted-foreground">
                        Utilidad neta:{" "}
                        <span
                          className={cn(
                            "font-semibold",
                            profit >= 0 ? "text-success" : "text-destructive",
                          )}
                        >
                          {formatMoneyAmount(profit, currency)}
                        </span>
                      </p>
                    </div>
                  </div>

                  {categoryShares.length > 0 ? (
                    <div className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                      <h2 className="text-base font-semibold text-foreground">
                        Participación por categoría
                      </h2>
                      <ul className="mt-3 space-y-2.5">
                        {categoryShares.map((share) => (
                          <li key={share.id}>
                            <div className="mb-1 flex items-center justify-between gap-2 text-sm">
                              <span className="inline-flex items-center gap-2 font-medium text-foreground">
                                <span
                                  className={cn(
                                    "size-2.5 rounded-sm",
                                    share.colorClass,
                                  )}
                                />
                                {share.label}
                              </span>
                              <span className="tabular-nums text-muted-foreground">
                                {share.percent}% ·{" "}
                                {formatMoneyAmount(share.amount, currency)}
                              </span>
                            </div>
                            <div className="h-1.5 overflow-hidden rounded-full bg-muted">
                              <div
                                className={cn("h-full rounded-full", share.colorClass)}
                                style={{ width: `${share.percent}%` }}
                              />
                            </div>
                          </li>
                        ))}
                      </ul>
                    </div>
                  ) : null}
                </section>
              </div>

              <RemindersCard
                title="Vencimientos y obligaciones"
                items={reminders}
                emptyLabel="Sin vencimientos pendientes en este ámbito."
                footer={
                  !isFleet && selectedVehicleId !== HOME_FLEET_SCOPE ? (
                    <Link
                      href={`/vehicles/${selectedVehicleId}/reminders`}
                      className="text-sm font-semibold text-primary hover:underline"
                    >
                      Ver recordatorios del vehículo
                    </Link>
                  ) : (
                    <Link
                      href={APP_ROUTES.vehicles}
                      className="text-sm font-semibold text-primary hover:underline"
                    >
                      Ir a mis vehículos
                    </Link>
                  )
                }
              />

              <div className="grid gap-4 lg:grid-cols-2">
                <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                  <h2 className="text-base font-semibold text-foreground">
                    Gastos del periodo
                  </h2>
                  {topExpenses.length === 0 ? (
                    <p className="mt-4 text-sm text-muted-foreground">
                      Sin gastos en este periodo.
                    </p>
                  ) : (
                    <div className="mt-3">
                      {topExpenses.map((expense) => {
                        const style = resolveExpenseCategoryStyle(
                          expense.categoryCode,
                          Boolean(expense.maintenance),
                        );
                        const vehicleHint = expenseVehicleLabel(expense);
                        return (
                          <TransactionRow
                            key={expense.id}
                            title={
                              expense.description?.trim() ||
                              expense.categoryName
                            }
                            subtitle={[vehicleHint, expense.categoryName]
                              .filter(Boolean)
                              .join(" · ")}
                            icon={style.icon}
                            iconAccent={style.iconAccent}
                            amount={-Math.abs(expense.amount)}
                            currency={expense.currency}
                            dateLabel={formatDateLabel(expense.date)}
                          />
                        );
                      })}
                      {extraExpenses > 0 ? (
                        <p className="mt-2 text-xs text-muted-foreground">
                          Y {extraExpenses} más en el periodo.
                        </p>
                      ) : null}
                    </div>
                  )}
                </section>

                <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                  <h2 className="text-base font-semibold text-foreground">
                    Ingresos del periodo
                  </h2>
                  {topIncomes.length === 0 ? (
                    <p className="mt-4 text-sm text-muted-foreground">
                      Sin ingresos en este periodo.
                    </p>
                  ) : (
                    <div className="mt-3">
                      {topIncomes.map((income) => {
                        const vehicleHint = incomeVehicleLabel(income);
                        return (
                          <TransactionRow
                            key={income.id}
                            title={income.description?.trim() || "Ingreso"}
                            subtitle={[vehicleHint, income.period]
                              .filter(Boolean)
                              .join(" · ")}
                            icon={Banknote}
                            iconAccent="success"
                            amount={Math.abs(income.amount)}
                            currency={income.currency}
                            dateLabel={formatDateLabel(income.date)}
                          />
                        );
                      })}
                      {extraIncomes > 0 ? (
                        <p className="mt-2 text-xs text-muted-foreground">
                          Y {extraIncomes} más en el periodo.
                        </p>
                      ) : null}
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
