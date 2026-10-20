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
  Pencil,
  Plus,
  RefreshCw,
  TrendingUp,
  Wallet,
  Wrench,
} from "lucide-react";

import { RegulatoryStatusRow } from "@/features/vehicles/vehicle-detail/components/regulatory-status-row";
import { SectionTabs } from "@/features/vehicles/vehicle-detail/components/section-tabs";
import { ServiceProgress } from "@/features/vehicles/vehicle-detail/components/service-progress";
import { VehicleDetailHeader } from "@/features/vehicles/vehicle-detail/components/vehicle-detail-header";
import type {
  IVehicleDetailEvent,
  IVehicleDetailFiche,
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  IVehicleDetailSample,
  VehicleDetailEventFilter,
  VehicleDetailSectionId,
} from "@/features/vehicles/types/vehicle-detail";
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
  fiche: IVehicleDetailFiche | null;
  sample: IVehicleDetailSample;
  activeSection: VehicleDetailSectionId;
  onSectionChange: (id: VehicleDetailSectionId) => void;
  eventFilter: VehicleDetailEventFilter;
  onEventFilterChange: (id: VehicleDetailEventFilter) => void;
  filteredEvents: readonly IVehicleDetailEvent[];
  expensesLoading: boolean;
  onRetry: () => void;
  errorMessage?: string;
}

function DetailSkeleton(): JSX.Element {
  return (
    <div className="space-y-6">
      <Skeleton className="h-36 rounded-2xl" />
      <Skeleton className="h-14 w-full rounded-xl" />
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-28 rounded-2xl" />
        ))}
      </div>
      <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_320px]">
        <Skeleton className="h-64 rounded-2xl" />
        <Skeleton className="h-64 rounded-2xl" />
      </div>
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
          <span className="text-muted-foreground">
            {metrics.monthExpenseTrendLabel}
          </span>
        }
      />
      <MetricCard
        label="Utilidad neta"
        icon={TrendingUp}
        amount={metrics.monthProfit}
        currency={metrics.currency}
        tone={profitTone}
        footer={
          <span className="text-muted-foreground">
            {metrics.monthProfitTrendLabel}
          </span>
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

function EssentialFiche({ fiche }: { fiche: IVehicleDetailFiche }): JSX.Element {
  const rows = [
    { label: "Placa", value: fiche.plate },
    { label: "Año modelo", value: String(fiche.modelYear) },
    {
      label: "Odómetro",
      value: `${new Intl.NumberFormat("es-CO").format(fiche.currentOdometer)} km`,
    },
    { label: "Combustible", value: fiche.fuelTypeLabel },
    { label: "Actividad", value: fiche.activityLabel },
    { label: "Color", value: fiche.color?.trim() || "—" },
  ];

  return (
    <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
      <h2 className="text-base font-semibold text-foreground">Ficha esencial</h2>
      <dl className="mt-3 grid gap-3 sm:grid-cols-2 lg:grid-cols-3">
        {rows.map((row) => (
          <div key={row.label}>
            <dt className="text-xs font-semibold tracking-wide text-muted-foreground uppercase">
              {row.label}
            </dt>
            <dd className="mt-0.5 text-sm font-medium text-foreground">
              {row.value}
            </dd>
          </div>
        ))}
      </dl>
    </section>
  );
}

/**
 * Presentational vehicle detail: CTAs, KPIs, essential fiche, timeline + side panel.
 */
export function VehicleDetailView({
  status,
  vehicleId,
  header,
  fiche,
  sample,
  activeSection,
  onSectionChange,
  eventFilter,
  onEventFilterChange,
  filteredEvents,
  expensesLoading,
  onRetry,
  errorMessage,
}: IVehicleDetailViewProps): JSX.Element {
  const breadcrumbName = header?.displayName ?? "Vehículo";
  const editHref = `${APP_ROUTES.vehicles}/${vehicleId}/edit`;
  const expenseHref = `${APP_ROUTES.vehicles}/${vehicleId}/expenses/new`;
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

          <div className="flex flex-col gap-2 sm:flex-row sm:flex-wrap">
            <Button asChild size="lg" className="gap-1.5 sm:min-w-[10rem]">
              <Link href={expenseHref}>
                <Plus className="size-4" aria-hidden />
                Registrar gasto
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              variant="secondary"
              className="gap-1.5 sm:min-w-[10rem]"
            >
              <Link href={fuelHref}>
                <Droplets className="size-4" aria-hidden />
                Registrar tanqueo
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              variant="secondary"
              className="gap-1.5 sm:min-w-[10rem]"
            >
              <Link href={incomeHref}>
                <Banknote className="size-4" aria-hidden />
                Registrar ingreso
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              variant="outline"
              className="gap-1.5 sm:min-w-[10rem]"
            >
              <Link href={editHref}>
                <Pencil className="size-4" aria-hidden />
                Editar
              </Link>
            </Button>
          </div>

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
              <MetricsRow metrics={sample.metrics} />

              {fiche ? <EssentialFiche fiche={fiche} /> : null}

              <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_320px] lg:items-start">
                <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                  <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                    <h2 className="text-base font-semibold text-foreground">
                      Historial de gastos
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
                      ariaLabel="Filtrar gastos"
                    />
                  </div>

                  {expensesLoading ? (
                    <div className="mt-4 space-y-3">
                      <Skeleton className="h-14 w-full rounded-xl" />
                      <Skeleton className="h-14 w-full rounded-xl" />
                      <Skeleton className="h-14 w-full rounded-xl" />
                    </div>
                  ) : null}

                  {!expensesLoading && filteredEvents.length === 0 ? (
                    <p className="mt-6 text-sm text-muted-foreground">
                      Aún no hay gastos registrados para este vehículo.
                    </p>
                  ) : null}

                  {!expensesLoading && filteredEvents.length > 0 ? (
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
                  ) : null}
                </section>

                <aside className="space-y-4">
                  <RemindersCard
                    title="Documentos y vencimientos"
                    items={sample.reminders}
                    emptyLabel="Sin vencimientos. Los recordatorios reales llegan con el spec 08."
                    footer={
                      <RegulatoryStatusRow rows={sample.regulatoryRows} />
                    }
                  />

                  <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                    <h2 className="text-base font-semibold text-foreground">
                      Próximo servicio
                    </h2>
                    <p className="mt-1 text-sm text-muted-foreground">
                      Estimación de ejemplo hasta el summary del spec 10.
                    </p>
                    <div className="mt-3">
                      <ServiceProgress progress={sample.serviceProgress} />
                    </div>
                  </section>
                </aside>
              </div>
            </>
          )}
        </>
      ) : null}
    </div>
  );
}
