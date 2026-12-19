"use client";

import type { JSX, ReactNode } from "react";
import Link from "next/link";
import {
  ChevronLeft,
  ChevronRight,
  Gauge,
  TrendingDown,
  TrendingUp,
  Wallet,
  Banknote,
} from "lucide-react";

import type { IDashboardApi } from "@/features/home/types/dashboard";
import type { ReportPeriodMode } from "@/features/vehicles/shared/lib/colombia-period";
import type { IMovementApiItem } from "@/features/vehicles/shared/types/movement";
import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import {
  CategoryBarChart,
  type ICategoryBarMonth,
} from "@/shared/components/category-bar-chart";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { formatMoneyAmount } from "@/shared/components/money-text";
import { PageHeader } from "@/shared/components/page-header";
import {
  PendientesCard,
  PendientesLinkFooter,
  type IPendienteRow,
} from "@/shared/components/pendientes-card";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { SearchableSelect } from "@/shared/components/searchable-select";
import { TransactionRow } from "@/shared/components/transaction-row";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formatCop } from "@/shared/lib/format-cop";
import { formatIsoDateEsCO, formatKm } from "@/shared/lib/format-es-co";
import {
  categoryCodeLabel,
  resultKindLabel,
} from "@/shared/lib/glossary-labels";
import { HOME_FLEET_SCOPE } from "@/features/home/constants/home-query-parsers";
import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import { cn } from "@/lib/utils";

export type HomeDashboardStatus =
  | "loading"
  | "empty_vehicles"
  | "empty_period"
  | "error"
  | "success";

export interface IHomeDashboardViewProps {
  status: HomeDashboardStatus;
  vehicles: readonly IVehicleListItem[];
  selectedVehicleId: string;
  onVehicleChange: (vehicleId: string) => void;
  periodMode: ReportPeriodMode;
  onPeriodModeChange: (mode: ReportPeriodMode) => void;
  periodLabel: string;
  onPrevPeriod: () => void;
  onNextPeriod: () => void;
  canGoNext: boolean;
  year: number;
  month: number;
  yearOptions: readonly number[];
  onYearChange: (year: number) => void;
  onMonthChange: (month: number) => void;
  dashboard: IDashboardApi | null;
  expenseDeltaLabel: string | null;
  incomeDeltaLabel: string | null;
  resultDeltaLabel: string | null;
  movements: readonly IMovementApiItem[];
  pendingRows: readonly IPendienteRow[];
  pendientesHref: string;
  vehiclesHref: string;
  onRetry: () => void;
  addVehicleHref: string;
  emptyVehiclesCta: ReactNode;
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

function formatCostPerKm(value: number | null | undefined): string {
  if (value == null) {
    return "—";
  }
  return `${formatCop(value)} / km`;
}

/**
 * Home dashboard presentation (wireframe §8.2).
 */
export function HomeDashboardView({
  status,
  vehicles,
  selectedVehicleId,
  onVehicleChange,
  periodMode,
  onPeriodModeChange,
  periodLabel,
  onPrevPeriod,
  onNextPeriod,
  canGoNext,
  year,
  month,
  yearOptions,
  onYearChange,
  onMonthChange,
  dashboard,
  expenseDeltaLabel,
  incomeDeltaLabel,
  resultDeltaLabel,
  movements,
  pendingRows,
  pendientesHref,
  vehiclesHref,
  onRetry,
  emptyVehiclesCta,
}: IHomeDashboardViewProps): JSX.Element {
  const displayMode = dashboard?.displayMode ?? "personal";
  const totals = dashboard?.totals;
  const showIncomes = displayMode === "work" || displayMode === "withIncome";
  const showResult = displayMode === "work" || displayMode === "withIncome";
  const resultTitle =
    resultKindLabel(totals?.resultKind, totals?.result) ||
    (displayMode === "withIncome" ? "Costo neto" : "Ganancia");
  const resultTone =
    totals?.result == null
      ? "default"
      : totals.resultKind === "profit"
        ? totals.result >= 0
          ? "success"
          : "destructive"
        : "default";

  const categoryColor: Record<string, string> = {
    fuel: "bg-amber-500",
    maintenance: "bg-sky-500",
    documents: "bg-violet-500",
    other: "bg-slate-400",
  };

  const categoryMonths: ICategoryBarMonth[] = (dashboard?.monthly ?? []).map(
    (item) => {
      const total =
        item.fuel + item.maintenance + item.documents + item.other || 1;
      const segments = [
        { id: "fuel", label: "Combustible", amount: item.fuel },
        {
          id: "maintenance",
          label: "Mantenimiento",
          amount: item.maintenance,
        },
        {
          id: "documents",
          label: "Documentos e impuestos",
          amount: item.documents,
        },
        { id: "other", label: "Otros", amount: item.other },
      ];
      return {
        id: String(item.month),
        label:
          MONTH_OPTIONS[item.month - 1]?.label.slice(0, 3) ??
          String(item.month),
        segments: segments.map((segment) => ({
          id: segment.id,
          label: segment.label,
          percent: Math.round((segment.amount / total) * 100),
          colorClass: categoryColor[segment.id] ?? "bg-slate-400",
        })),
      };
    },
  );

  const categoryLegend = [
    { id: "fuel", label: "Combustible", colorClass: categoryColor.fuel },
    {
      id: "maintenance",
      label: "Mantenimiento",
      colorClass: categoryColor.maintenance,
    },
    {
      id: "documents",
      label: "Documentos e impuestos",
      colorClass: categoryColor.documents,
    },
    { id: "other", label: "Otros", colorClass: categoryColor.other },
  ];

  return (
    <div className="mx-auto w-full max-w-7xl space-y-6">
      <PageHeader
        title="Inicio"
        description="Control de tus vehículos y gastos"
      />

      {status === "loading" ? (
        <div className="space-y-4">
          <Skeleton className="h-14 w-full rounded-xl" />
          <Skeleton className="h-36 rounded-2xl" />
          <div className="grid gap-3 sm:grid-cols-2 lg:grid-cols-4">
            <Skeleton className="h-28 rounded-2xl" />
            <Skeleton className="h-28 rounded-2xl" />
            <Skeleton className="h-28 rounded-2xl" />
            <Skeleton className="h-28 rounded-2xl" />
          </div>
        </div>
      ) : null}

      {status === "empty_vehicles" ? (
        <section className="rounded-2xl bg-surface-card p-6 text-center shadow-sm ring-1 ring-border/60">
          <p className="text-base font-medium text-foreground">
            Aún no tienes vehículos. Agrega el primero para empezar.
          </p>
          <div className="mt-4 flex justify-center">{emptyVehiclesCta}</div>
        </section>
      ) : null}

      {status === "error" ? (
        <QueryErrorState
          title="No pudimos cargar el inicio"
          message="Revisa tu conexión e inténtalo de nuevo."
          onRetry={onRetry}
        />
      ) : null}

      {status === "success" || status === "empty_period" ? (
        <>
          <div className="flex flex-col gap-3 rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 lg:flex-row lg:items-center lg:justify-between">
            <SearchableSelect
              className="w-full lg:max-w-xs"
              options={[
                { id: HOME_FLEET_SCOPE, label: "Todos mis vehículos" },
                ...vehicles.map((vehicle) => ({
                  id: vehicle.id,
                  label: `${vehicle.displayName} · ${vehicle.plate}`,
                })),
              ]}
              value={selectedVehicleId}
              onChange={onVehicleChange}
              placeholder="Todos mis vehículos"
            />
            <div className="flex flex-wrap items-center gap-2">
              <Button
                type="button"
                variant="outline"
                size="icon"
                className="min-h-11 min-w-11"
                aria-label="Periodo anterior"
                onClick={onPrevPeriod}
              >
                <ChevronLeft className="size-4" />
              </Button>
              <span className="min-w-[10rem] text-center text-sm font-semibold">
                {periodLabel}
              </span>
              <Button
                type="button"
                variant="outline"
                size="icon"
                className="min-h-11 min-w-11"
                aria-label="Periodo siguiente"
                disabled={!canGoNext}
                onClick={onNextPeriod}
              >
                <ChevronRight className="size-4" />
              </Button>
              <FilterChips
                options={[
                  { id: "month", label: "Mes" },
                  { id: "year", label: "Año" },
                ]}
                value={periodMode}
                onChange={(id) =>
                  onPeriodModeChange(id as ReportPeriodMode)
                }
                ariaLabel="Ver por"
              />
              {periodMode === "year" ? (
                <SearchableSelect
                  className="w-28"
                  options={yearOptions.map((option) => ({
                    id: String(option),
                    label: String(option),
                  }))}
                  value={String(year)}
                  onChange={(next) => onYearChange(Number(next))}
                />
              ) : (
                <SearchableSelect
                  className="w-36"
                  options={MONTH_OPTIONS.map((option) => ({
                    id: String(option.value),
                    label: option.label,
                  }))}
                  value={String(month)}
                  onChange={(next) => onMonthChange(Number(next))}
                />
              )}
            </div>
          </div>

          <PendientesCard
            title="Lo que viene"
            items={pendingRows}
            emptyLabel="No tienes pendientes. Agrega el vencimiento de tu SOAT."
            footer={
              <PendientesLinkFooter
                href={pendientesHref}
                label="Ver todos los pendientes →"
              />
            }
          />

          {status === "empty_period" ? (
            <p className="text-sm text-muted-foreground">
              Todavía no hay movimientos en este periodo. Registra tu primer
              tanqueo o gasto.
            </p>
          ) : null}

          <div
            className={cn(
              "grid gap-4",
              showResult && showIncomes
                ? "sm:grid-cols-2 xl:grid-cols-4"
                : "sm:grid-cols-2",
            )}
          >
            <MetricCard
              label="Gastos"
              icon={Wallet}
              amount={totals?.expenses ?? 0}
              footer={
                <span className="text-muted-foreground">
                  {expenseDeltaLabel ??
                    (totals?.monthlyAverage != null
                      ? `Promedio mensual: ${formatCop(totals.monthlyAverage)}`
                      : "Aún no hay un mes completo para calcular tu promedio.")}
                </span>
              }
            />
            {showIncomes ? (
              <MetricCard
                label="Ingresos"
                icon={Banknote}
                amount={totals?.incomes ?? 0}
                tone="success"
                footer={
                  <span className="text-muted-foreground">
                    {incomeDeltaLabel ?? ""}
                  </span>
                }
              />
            ) : null}
            {showResult ? (
              <MetricCard
                label={resultTitle}
                icon={
                  (totals?.result ?? 0) >= 0 ? TrendingUp : TrendingDown
                }
                amount={totals?.result ?? 0}
                tone={resultTone}
                footer={
                  <span className="text-muted-foreground">
                    {resultDeltaLabel ?? ""}
                  </span>
                }
              />
            ) : null}
            <MetricCard
              label="Costo por km"
              icon={Gauge}
              value={
                <span className="text-foreground">
                  {formatCostPerKm(totals?.costPerKm ?? null)}
                </span>
              }
              footer={
                <span className="text-muted-foreground">
                  {totals?.kmTotal
                    ? `${formatKm(totals.kmTotal)} recorridos`
                    : "Registra el kilometraje en tu próximo tanqueo para calcular el costo por km."}
                </span>
              }
            />
          </div>

          {(dashboard?.vehicles.length ?? 0) > 0 ? (
            <section className="overflow-hidden rounded-2xl bg-surface-card shadow-sm ring-1 ring-border/60">
              <div className="flex items-center justify-between border-b border-border px-4 py-3">
                <h2 className="text-base font-semibold">Mis vehículos</h2>
                <Link
                  href={vehiclesHref}
                  className="text-sm font-semibold text-primary hover:underline"
                >
                  Ver lista →
                </Link>
              </div>
              <div className="overflow-x-auto">
                <table className="w-full min-w-[40rem] text-left text-sm">
                  <thead className="bg-muted/40 text-muted-foreground">
                    <tr>
                      <th className="px-3 py-3 font-semibold">Vehículo</th>
                      <th className="px-3 py-3 font-semibold">Gastos</th>
                      {showIncomes ? (
                        <th className="px-3 py-3 font-semibold">Ingresos</th>
                      ) : null}
                      {showResult ? (
                        <th className="px-3 py-3 font-semibold">Resultado</th>
                      ) : null}
                      <th className="px-3 py-3 font-semibold">Km</th>
                      <th className="px-3 py-3 font-semibold">$/km</th>
                    </tr>
                  </thead>
                  <tbody>
                    {[...(dashboard?.vehicles ?? [])]
                      .sort((a, b) => b.expenses - a.expenses)
                      .map((row) => (
                        <tr
                          key={row.vehicleId}
                          className="border-t border-border/70"
                        >
                          <td className="px-3 py-3">
                            <Link
                              href={`/vehicles/${row.vehicleId}`}
                              className="font-medium text-primary hover:underline"
                            >
                              {row.name} · {row.plate}
                            </Link>
                          </td>
                          <td className="px-3 py-3">
                            {formatMoneyAmount(row.expenses)}
                          </td>
                          {showIncomes ? (
                            <td className="px-3 py-3">
                              {row.incomes > 0
                                ? formatMoneyAmount(row.incomes)
                                : "—"}
                            </td>
                          ) : null}
                          {showResult ? (
                            <td className="px-3 py-3">
                              {row.resultKind
                                ? formatMoneyAmount(row.result ?? 0)
                                : "—"}
                            </td>
                          ) : null}
                          <td className="px-3 py-3">
                            {row.km > 0 ? formatKm(row.km) : "—"}
                          </td>
                          <td className="px-3 py-3">
                            {formatCostPerKm(row.costPerKm)}
                          </td>
                        </tr>
                      ))}
                  </tbody>
                </table>
              </div>
            </section>
          ) : null}

          <div className="grid gap-4 lg:grid-cols-2">
            <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60">
              <h2 className="text-base font-semibold">
                En qué se va la plata
              </h2>
              {periodMode === "year" && categoryMonths.length > 0 ? (
                <div className="mt-4">
                  <CategoryBarChart
                    title=""
                    months={categoryMonths}
                    legend={categoryLegend}
                    className="shadow-none ring-0"
                  />
                </div>
              ) : null}
              <ul className="mt-4 space-y-2">
                {(dashboard?.categories ?? []).map((category) => (
                  <li
                    key={category.code}
                    className="flex items-center justify-between gap-3 text-sm"
                  >
                    <span className="inline-flex items-center gap-2">
                      <span
                        className={cn(
                          "size-2.5 rounded-full",
                          categoryColor[category.code] ?? "bg-slate-400",
                        )}
                        aria-hidden
                      />
                      {category.label || categoryCodeLabel(category.code)}
                    </span>
                    <span className="tabular-nums text-muted-foreground">
                      {category.percent}% · {formatMoneyAmount(category.amount)}
                    </span>
                  </li>
                ))}
                {(dashboard?.categories.length ?? 0) === 0 ? (
                  <li className="text-sm text-muted-foreground">
                    Todavía no hay movimientos en este periodo.
                  </li>
                ) : null}
              </ul>
            </section>

            <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60">
              <div className="flex items-center justify-between gap-2">
                <h2 className="text-base font-semibold">
                  Últimos movimientos
                </h2>
                <Link
                  href={
                    selectedVehicleId !== HOME_FLEET_SCOPE
                      ? `/vehicles/${selectedVehicleId}?tab=historial`
                      : vehiclesHref
                  }
                  className="text-sm font-semibold text-primary hover:underline"
                >
                  Ver todos →
                </Link>
              </div>
              <ul className="mt-4 space-y-2">
                {movements.map((movement) => {
                  const style = resolveExpenseCategoryStyle(
                    movement.categoryCode ?? movement.kind,
                  );
                  return (
                    <TransactionRow
                      key={`${movement.kind}-${movement.id}`}
                      icon={style.icon}
                      iconAccent={
                        movement.kind === "income" ? "success" : style.iconAccent
                      }
                      title={movement.title}
                      subtitle={`${movement.vehicleName} · ${movement.plate}`}
                      amount={movement.signedAmount}
                      dateLabel={formatIsoDateEsCO(movement.date)}
                    />
                  );
                })}
                {movements.length === 0 ? (
                  <li className="text-sm text-muted-foreground">
                    Todavía no hay movimientos en este periodo.
                  </li>
                ) : null}
              </ul>
            </section>
          </div>
        </>
      ) : null}
    </div>
  );
}
