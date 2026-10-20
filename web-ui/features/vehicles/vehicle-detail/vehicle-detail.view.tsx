import type { JSX } from "react";
import Link from "next/link";
import {
  AlertTriangle,
  Banknote,
  Droplets,
  FileText,
  Fuel,
  Gauge,
  LayoutDashboard,
  RefreshCw,
  TrendingUp,
  Wallet,
  Wrench,
} from "lucide-react";

import { RegulatoryStatusRow } from "@/features/vehicles/vehicle-detail/components/regulatory-status-row";
import { SectionTabs } from "@/features/vehicles/vehicle-detail/components/section-tabs";
import { ServiceProgress } from "@/features/vehicles/vehicle-detail/components/service-progress";
import { VehicleDetailHeader } from "@/features/vehicles/vehicle-detail/components/vehicle-detail-header";
import {
  CATEGORY_CHART_LEGEND,
} from "@/features/vehicles/vehicle-detail/constants/sample-vehicle-detail";
import type {
  IVehicleDetailEvent,
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  IVehicleDetailSample,
  VehicleDetailEventFilter,
  VehicleDetailSectionId,
} from "@/features/vehicles/types/vehicle-detail";
import { CategoryBarChart } from "@/shared/components/category-bar-chart";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { MoneyText } from "@/shared/components/money-text";
import { RemindersCard } from "@/shared/components/reminders-card";
import { TransactionRow } from "@/shared/components/transaction-row";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";

export type VehicleDetailStatus =
  | "loading"
  | "success"
  | "empty_sections"
  | "error_retry"
  | "error"
  | "not_found";

export interface IVehicleDetailViewProps {
  status: VehicleDetailStatus;
  vehicleId: string;
  header: IVehicleDetailHeader | null;
  sample: IVehicleDetailSample;
  activeSection: VehicleDetailSectionId;
  onSectionChange: (id: VehicleDetailSectionId) => void;
  eventFilter: VehicleDetailEventFilter;
  onEventFilterChange: (id: VehicleDetailEventFilter) => void;
  filteredEvents: readonly IVehicleDetailEvent[];
  onRetry: () => void;
  errorMessage?: string;
}

function DetailSkeleton(): JSX.Element {
  return (
    <div className="space-y-6">
      <Skeleton className="h-36 rounded-2xl" />
      <Skeleton className="h-12 w-full rounded-xl" />
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-28 rounded-2xl" />
        ))}
      </div>
      <div className="grid gap-4 lg:grid-cols-2">
        <Skeleton className="h-64 rounded-2xl" />
        <Skeleton className="h-64 rounded-2xl" />
      </div>
      <Skeleton className="h-48 rounded-2xl" />
    </div>
  );
}

function SectionEmpty({
  title,
  description,
}: {
  title: string;
  description: string;
}): JSX.Element {
  return (
    <div className="rounded-2xl bg-surface-card px-6 py-12 text-center shadow-sm ring-1 ring-border/60">
      <p className="text-lg font-semibold text-foreground">{title}</p>
      <p className="mt-1 text-sm text-muted-foreground">{description}</p>
    </div>
  );
}

function MetricsRow({ metrics }: { metrics: IVehicleDetailMetrics }): JSX.Element {
  const profitTone = metrics.monthProfit >= 0 ? "success" : "destructive";

  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
      <MetricCard
        label="Gasto del mes"
        icon={Wallet}
        amount={metrics.monthExpense}
        currency={metrics.currency}
        footer={
          <span className="text-success">{metrics.monthExpenseTrendLabel}</span>
        }
      />
      <MetricCard
        label="Utilidad neta"
        icon={TrendingUp}
        amount={metrics.monthProfit}
        currency={metrics.currency}
        tone={profitTone}
        footer={
          <span className="text-success">{metrics.monthProfitTrendLabel}</span>
        }
      />
      <MetricCard
        label="Costo por kilómetro"
        icon={Gauge}
        value={
          metrics.costPerKm == null ? (
            <span className="text-muted-foreground">—</span>
          ) : (
            <span className="text-foreground">
              <MoneyText
                amount={metrics.costPerKm}
                currency={metrics.currency}
              />
              <span className="text-base font-semibold text-muted-foreground">
                {" "}
                /km
              </span>
            </span>
          )
        }
      />
      <MetricCard
        label="Rendimiento"
        icon={Fuel}
        value={
          metrics.consumptionKmPerGallon == null ? (
            <span className="text-muted-foreground">—</span>
          ) : (
            <span className="text-foreground">
              {metrics.consumptionKmPerGallon.toLocaleString("es-CO", {
                maximumFractionDigits: 1,
              })}{" "}
              <span className="text-base font-semibold text-muted-foreground">
                km/galón
              </span>
            </span>
          )
        }
      />
    </div>
  );
}

/**
 * Presentational vehicle detail aligned with detalle-web.png.
 */
export function VehicleDetailView({
  status,
  vehicleId,
  header,
  sample,
  activeSection,
  onSectionChange,
  eventFilter,
  onEventFilterChange,
  filteredEvents,
  onRetry,
  errorMessage,
}: IVehicleDetailViewProps): JSX.Element {
  const breadcrumbName = header?.displayName ?? "Vehículo";
  const fuelHref = `${APP_ROUTES.vehicles}/${vehicleId}/fuel/new`;
  const incomeHref = `${APP_ROUTES.vehicles}/${vehicleId}/incomes/new`;

  const sectionOptions = [
    {
      id: "summary" as const,
      label: "Resumen",
      icon: LayoutDashboard,
    },
    {
      id: "expenses" as const,
      label: "Gastos",
      icon: Wallet,
      count: sample.sectionCounts.expenses,
    },
    {
      id: "fuel" as const,
      label: "Combustible",
      icon: Droplets,
      count: sample.sectionCounts.fuel,
    },
    {
      id: "maintenance" as const,
      label: "Mantenimientos",
      icon: Wrench,
      count: sample.sectionCounts.maintenance,
    },
    {
      id: "incomes" as const,
      label: "Ingresos",
      icon: Banknote,
      count: sample.sectionCounts.incomes,
    },
    {
      id: "documents" as const,
      label: "Documentos",
      icon: FileText,
      count: sample.sectionCounts.documents,
    },
  ];

  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <nav aria-label="Migas de pan" className="text-sm text-muted-foreground">
        <Link href={APP_ROUTES.vehicles} className="hover:text-primary">
          Vehículos
        </Link>
        <span className="mx-2">/</span>
        <span className="font-medium text-foreground">{breadcrumbName}</span>
      </nav>

      {status === "loading" ? <DetailSkeleton /> : null}

      {status === "not_found" ? (
        <div className="flex flex-col items-center justify-center gap-4 rounded-2xl bg-surface-card px-6 py-16 text-center shadow-sm ring-1 ring-border/60">
          <AlertTriangle className="size-10 text-warning" aria-hidden />
          <div className="space-y-1">
            <p className="text-lg font-semibold text-foreground">
              Vehículo no encontrado
            </p>
            <p className="text-sm text-muted-foreground">
              No existe o no tienes permiso para verlo.
            </p>
          </div>
          <Button asChild variant="outline">
            <Link href={APP_ROUTES.vehicles}>Volver a la lista</Link>
          </Button>
        </div>
      ) : null}

      {status === "error_retry" || status === "error" ? (
        <div className="flex flex-col items-center justify-center gap-4 rounded-2xl bg-surface-card px-6 py-16 text-center shadow-sm ring-1 ring-border/60">
          <AlertTriangle className="size-10 text-destructive" aria-hidden />
          <div className="space-y-1">
            <p className="text-lg font-semibold text-foreground">
              No pudimos cargar el vehículo
            </p>
            <p className="text-sm text-muted-foreground">
              {errorMessage ??
                (status === "error_retry"
                  ? "Reintentando automáticamente…"
                  : "Revisa tu conexión e inténtalo de nuevo.")}
            </p>
          </div>
          {status === "error" ? (
            <Button
              type="button"
              variant="outline"
              onClick={onRetry}
              className="gap-1.5"
            >
              <RefreshCw className="size-4" aria-hidden />
              Recargar
            </Button>
          ) : null}
        </div>
      ) : null}

      {status === "success" || status === "empty_sections" ? (
        <>
          {header ? <VehicleDetailHeader header={header} /> : null}

          <SectionTabs
            options={sectionOptions}
            value={activeSection}
            onChange={(id) => onSectionChange(id as VehicleDetailSectionId)}
          />

          {activeSection !== "summary" ? (
            <SectionEmpty
              title={`Sección ${sectionOptions.find((option) => option.id === activeSection)?.label ?? ""}`}
              description="Esta pestaña se cableará cuando existan los endpoints de dominio correspondientes."
            />
          ) : (
            <>
              <div className="flex flex-wrap gap-2">
                <Button asChild variant="outline" size="sm">
                  <Link href={fuelHref}>Registrar tanqueo</Link>
                </Button>
                <Button asChild variant="outline" size="sm">
                  <Link href={incomeHref}>Registrar ingreso</Link>
                </Button>
              </div>

              <MetricsRow metrics={sample.metrics} />

              <div className="grid gap-4 lg:grid-cols-2">
                <div className="space-y-4">
                  <CategoryBarChart
                    months={sample.chartMonths}
                    legend={CATEGORY_CHART_LEGEND}
                  />
                  <ServiceProgress progress={sample.serviceProgress} />
                </div>
                <RemindersCard items={sample.reminders} />
              </div>

              <RegulatoryStatusRow rows={sample.regulatoryRows} />

              <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <h2 className="text-base font-semibold text-foreground">
                    Últimos eventos registrados
                  </h2>
                  <FilterChips
                    options={[
                      { id: "all", label: "Todos" },
                      { id: "fuel", label: "Combustible" },
                      { id: "workshop", label: "Taller" },
                      { id: "documents", label: "Documentos" },
                    ]}
                    value={eventFilter}
                    onChange={(id) =>
                      onEventFilterChange(id as VehicleDetailEventFilter)
                    }
                    ariaLabel="Filtrar eventos"
                  />
                </div>

                {filteredEvents.length === 0 ? (
                  <p className="mt-6 text-sm text-muted-foreground">
                    No hay eventos en este filtro.
                  </p>
                ) : (
                  <div className="mt-2">
                    {filteredEvents.map((event) => (
                      <TransactionRow
                        key={event.id}
                        icon={event.icon}
                        title={event.title}
                        subtitle={event.subtitle}
                        categoryLabel={event.categoryLabel}
                        categoryTone={event.categoryTone}
                        amount={event.amount}
                        currency={event.currency}
                        dateLabel={event.dateLabel}
                      />
                    ))}
                  </div>
                )}
              </section>
            </>
          )}
        </>
      ) : null}
    </div>
  );
}
