import type { JSX, ReactNode } from "react";
import Link from "next/link";
import {
  AlertTriangle,
  Banknote,
  Droplets,
  LayoutDashboard,
  LayoutList,
  Paperclip,
  Pencil,
  Plus,
  RefreshCw,
  Trash2,
  TrendingUp,
  Wallet,
  Wrench,
} from "lucide-react";

import { EfficiencyMetricsCard } from "@/features/vehicles/vehicle-detail/components/efficiency-metrics-card";
import { SectionTabs } from "@/features/vehicles/vehicle-detail/components/section-tabs";
import { ServiceProgress } from "@/features/vehicles/vehicle-detail/components/service-progress";
import { VehicleDetailHeader } from "@/features/vehicles/vehicle-detail/components/vehicle-detail-header";
import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import type {
  IServiceProgress,
  IVehicleDetailEvent,
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  VehicleDetailEventFilter,
  VehicleDetailSectionId,
} from "@/features/vehicles/shared/types/vehicle-detail";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type { IVehicleFuelLogApiItem } from "@/features/vehicles/shared/types/vehicle-fuel-log";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import { INCOME_PERIOD_OPTIONS } from "@/features/vehicles/capture/income/types/income-form-schema";
import {
  FilterChips,
  type FilterChipAccent,
} from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import { RemindersCard, type IReminderRow } from "@/shared/components/reminders-card";
import { TransactionRow } from "@/shared/components/transaction-row";
import {
  VEHICLE_ACTION_ADD_EXPENSE,
  VEHICLE_ACTION_ADD_FUEL,
  VEHICLE_ACTION_ADD_INCOME,
  vehicleDetailHref,
} from "@/features/vehicles/shared/constants/vehicle-actions";
import { Button } from "@/shared/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";

export type VehicleDetailStatus =
  | "loading"
  | "success"
  | "error_retry"
  | "error"
  | "not_found";

export interface IVehicleDetailViewProps {
  status: VehicleDetailStatus;
  vehicleId: string;
  header: IVehicleDetailHeader | null;
  metrics: IVehicleDetailMetrics;
  sectionCounts: Record<VehicleDetailSectionId, number>;
  reminders: readonly IReminderRow[];
  nextServiceProgress: IServiceProgress | null;
  nextServiceDueLabel: string | null;
  activeSection: VehicleDetailSectionId;
  onSectionChange: (id: VehicleDetailSectionId) => void;
  eventFilter: VehicleDetailEventFilter;
  onEventFilterChange: (id: VehicleDetailEventFilter) => void;
  filteredEvents: readonly IVehicleDetailEvent[];
  tabExpenses: readonly IVehicleExpenseApiItem[];
  fuelLogs: readonly IVehicleFuelLogApiItem[];
  incomes: readonly IVehicleIncomeApiItem[];
  sectionLoading: boolean;
  expensesLoading: boolean;
  onRetry: () => void;
  errorMessage?: string;
  onEditExpense: (expense: IVehicleExpenseApiItem) => void;
  onDeleteExpense: (expenseId: string) => void;
  onEditIncome: (income: IVehicleIncomeApiItem) => void;
  onDeleteIncome: (incomeId: string) => void;
  onDeleteFuel: (expenseId: string) => void;
  onPreviewAttachment: (attachmentId: string) => void;
  deleteConfirmOpen: boolean;
  onDeleteConfirmOpenChange: (open: boolean) => void;
  onConfirmDeleteVehicle: () => void;
  deleteVehiclePending: boolean;
}

function eventAccent(
  filter: IVehicleDetailEvent["filter"],
): FilterChipAccent {
  if (filter === "fuel") {
    return "warning";
  }
  if (filter === "workshop") {
    return "info";
  }
  if (filter === "income") {
    return "success";
  }
  return "muted";
}

function formatDate(isoDate: string): string {
  const date = new Date(`${isoDate}T12:00:00`);
  if (Number.isNaN(date.getTime())) {
    return isoDate;
  }
  return date.toLocaleDateString("es-CO", {
    day: "2-digit",
    month: "short",
    year: "numeric",
  });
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

function RowActions({
  onEdit,
  onDelete,
}: {
  onEdit?: () => void;
  onDelete: () => void;
}): JSX.Element {
  return (
    <>
      {onEdit ? (
        <button
          type="button"
          className="inline-flex items-center gap-1 text-xs font-semibold text-primary hover:underline"
          onClick={onEdit}
        >
          <Pencil className="size-3" aria-hidden />
          Editar
        </button>
      ) : null}
      <button
        type="button"
        className="inline-flex items-center gap-1 text-xs font-semibold text-destructive hover:underline"
        onClick={onDelete}
      >
        <Trash2 className="size-3" aria-hidden />
        Eliminar
      </button>
    </>
  );
}

function AttachmentButton({
  onClick,
}: {
  onClick: () => void;
}): JSX.Element {
  return (
    <button
      type="button"
      className="inline-flex size-8 shrink-0 items-center justify-center rounded-lg border border-border bg-background text-primary shadow-sm transition-colors hover:bg-muted hover:text-primary focus-visible:outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
      aria-label="Ver foto"
      title="Ver foto"
      onClick={onClick}
    >
      <Paperclip className="size-4" aria-hidden />
    </button>
  );
}

function expenseSubtitle(expense: IVehicleExpenseApiItem): string {
  if (expense.maintenance) {
    const lineCount = expense.maintenance.items.length;
    const linesHint =
      lineCount > 0
        ? `${lineCount} ${lineCount === 1 ? "línea" : "líneas"}`
        : null;
    return [
      expense.maintenance.type,
      expense.maintenance.notes,
      linesHint,
      `${new Intl.NumberFormat("es-CO").format(expense.odometer)} km`,
    ]
      .filter(Boolean)
      .join(" · ");
  }

  return [
    expense.providerName,
    `${new Intl.NumberFormat("es-CO").format(expense.odometer)} km`,
  ]
    .filter(Boolean)
    .join(" · ");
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
        label="Ingreso del mes"
        icon={Banknote}
        amount={metrics.monthIncome}
        currency={metrics.currency}
        tone="success"
        footer={
          <span className="text-muted-foreground">
            {metrics.monthIncomeTrendLabel}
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
      <EfficiencyMetricsCard
        costPerKm={metrics.costPerKm}
        consumptionKmPerGallon={metrics.consumptionKmPerGallon}
        currency={metrics.currency}
      />
    </div>
  );
}

/**
 * Presentational vehicle detail: header, CTAs, section tabs with live lists.
 */
export function VehicleDetailView({
  status,
  vehicleId,
  header,
  metrics,
  sectionCounts,
  reminders,
  nextServiceProgress,
  nextServiceDueLabel,
  activeSection,
  onSectionChange,
  eventFilter,
  onEventFilterChange,
  filteredEvents,
  tabExpenses,
  fuelLogs,
  incomes,
  sectionLoading,
  expensesLoading,
  onRetry,
  errorMessage,
  onEditExpense,
  onDeleteExpense,
  onEditIncome,
  onDeleteIncome,
  onDeleteFuel,
  onPreviewAttachment,
  deleteConfirmOpen,
  onDeleteConfirmOpenChange,
  onConfirmDeleteVehicle,
  deleteVehiclePending,
}: IVehicleDetailViewProps): JSX.Element {
  const breadcrumbName = header?.displayName ?? "Vehículo";
  const editHref = `${APP_ROUTES.vehicles}/${vehicleId}/edit`;
  const expenseHref = vehicleDetailHref(vehicleId, VEHICLE_ACTION_ADD_EXPENSE);
  const fuelHref = vehicleDetailHref(vehicleId, VEHICLE_ACTION_ADD_FUEL);
  const incomeHref = vehicleDetailHref(vehicleId, VEHICLE_ACTION_ADD_INCOME);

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
      count: sectionCounts.expenses,
    },
    {
      id: "fuel" as const,
      label: "Combustible",
      icon: Droplets,
      count: sectionCounts.fuel,
    },
    {
      id: "incomes" as const,
      label: "Ingresos",
      icon: Banknote,
      count: sectionCounts.incomes,
    },
  ];

  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <nav aria-label="Migas de pan" className="text-sm text-muted-foreground">
        <Link href={APP_ROUTES.vehicles} className="hover:text-primary">
          Mis vehículos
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

      {status === "success" ? (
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
              className="gap-1.5 bg-warning text-white hover:bg-warning/90 sm:min-w-[10rem]"
            >
              <Link href={fuelHref}>
                <Droplets className="size-4" aria-hidden />
                Registrar tanqueo
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              className="gap-1.5 bg-success text-white hover:bg-success/90 sm:min-w-[10rem]"
            >
              <Link href={incomeHref}>
                <Banknote className="size-4" aria-hidden />
                Registrar ingreso
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              className="gap-1.5 border-transparent bg-info/15 text-info hover:bg-info/25 sm:min-w-[10rem]"
            >
              <Link href={editHref}>
                <Pencil className="size-4" aria-hidden />
                Editar
              </Link>
            </Button>
            <Button
              type="button"
              size="lg"
              variant="outline"
              className="gap-1.5 border-destructive/40 text-destructive hover:bg-destructive/10 sm:min-w-[10rem]"
              onClick={() => onDeleteConfirmOpenChange(true)}
            >
              <Trash2 className="size-4" aria-hidden />
              Eliminar vehículo
            </Button>
          </div>

          <SectionTabs
            options={sectionOptions}
            value={activeSection}
            onChange={(id) => onSectionChange(id as VehicleDetailSectionId)}
          />

          {sectionLoading ? (
            <div className="space-y-2">
              <Skeleton className="h-12 w-full rounded-xl" />
              <Skeleton className="h-12 w-full rounded-xl" />
              <Skeleton className="h-12 w-full rounded-xl" />
            </div>
          ) : null}

          {!sectionLoading && activeSection === "expenses" ? (
            tabExpenses.length === 0 ? (
              <SectionEmpty
                title="Sin gastos"
                description="Aún no hay gastos registrados (el combustible tiene su propia pestaña)."
              />
            ) : (
              <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
                {tabExpenses.map((expense) => {
                  const style = resolveExpenseCategoryStyle(
                    expense.categoryCode,
                    Boolean(expense.maintenance),
                  );
                  const titleAccessory: ReactNode = expense.attachmentId ? (
                    <AttachmentButton
                      onClick={() =>
                        onPreviewAttachment(expense.attachmentId!)
                      }
                    />
                  ) : null;
                  return (
                    <TransactionRow
                      key={expense.id}
                      icon={style.icon}
                      title={
                        expense.description?.trim() || expense.categoryName
                      }
                      subtitle={expenseSubtitle(expense)}
                      categoryLabel={expense.categoryName}
                      categoryTone={style.categoryTone}
                      iconAccent={style.iconAccent}
                      amount={-Math.abs(expense.amount)}
                      currency={expense.currency}
                      dateLabel={formatDate(expense.date)}
                      titleAccessory={titleAccessory}
                      actions={
                        <RowActions
                          onEdit={() => onEditExpense(expense)}
                          onDelete={() => onDeleteExpense(expense.id)}
                        />
                      }
                    />
                  );
                })}
              </section>
            )
          ) : null}

          {!sectionLoading && activeSection === "fuel" ? (
            fuelLogs.length === 0 ? (
              <SectionEmpty
                title="Sin tanqueos"
                description="Aún no hay registros de combustible para este vehículo."
              />
            ) : (
              <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
                {fuelLogs.map((log) => (
                  <TransactionRow
                    key={log.id}
                    icon={Droplets}
                    title={`${log.gallons.toLocaleString("es-CO", { maximumFractionDigits: 2 })} gal · ${log.fuelType}`}
                    subtitle={[
                      `${new Intl.NumberFormat("es-CO").format(log.odometer)} km`,
                      log.isFullTank ? "Tanque lleno" : "Parcial",
                      `$${new Intl.NumberFormat("es-CO").format(log.pricePerGallon)}/gal`,
                    ].join(" · ")}
                    categoryLabel="Combustible"
                    categoryTone="info"
                    iconAccent="warning"
                    amount={-Math.abs(log.amount)}
                    currency={log.currency}
                    dateLabel={formatDate(log.date)}
                    actions={
                      <RowActions
                        onDelete={() => onDeleteFuel(log.expenseId)}
                      />
                    }
                  />
                ))}
              </section>
            )
          ) : null}

          {!sectionLoading && activeSection === "incomes" ? (
            incomes.length === 0 ? (
              <SectionEmpty
                title="Sin ingresos"
                description="Aún no hay ingresos registrados para este vehículo."
              />
            ) : (
              <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
                {incomes.map((income) => {
                  const periodLabel =
                    INCOME_PERIOD_OPTIONS.find(
                      (option) => option.value === income.period,
                    )?.label ?? income.period;
                  return (
                    <TransactionRow
                      key={income.id}
                      icon={Banknote}
                      title={income.description?.trim() || "Ingreso"}
                      subtitle={periodLabel}
                      categoryLabel="Ingreso"
                      categoryTone="success"
                      iconAccent="success"
                      amount={Math.abs(income.amount)}
                      currency={income.currency}
                      dateLabel={formatDate(income.date)}
                      actions={
                        <RowActions
                          onEdit={() => onEditIncome(income)}
                          onDelete={() => onDeleteIncome(income.id)}
                        />
                      }
                    />
                  );
                })}
              </section>
            )
          ) : null}

          {!sectionLoading && activeSection === "summary" ? (
            <>
              <MetricsRow metrics={metrics} />

              <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_320px] lg:items-start">
                <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60 sm:p-6">
                  <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                    <h2 className="text-base font-semibold text-foreground">
                      Historial
                    </h2>
                    <FilterChips
                      options={[
                        {
                          id: "all",
                          label: "Todos",
                          icon: LayoutList,
                          accent: "primary",
                        },
                        {
                          id: "fuel",
                          label: "Combustible",
                          icon: Droplets,
                          accent: "warning",
                        },
                        {
                          id: "workshop",
                          label: "Taller",
                          icon: Wrench,
                          accent: "info",
                        },
                        {
                          id: "income",
                          label: "Ingresos",
                          icon: Banknote,
                          accent: "success",
                        },
                        {
                          id: "other",
                          label: "Otros",
                          icon: Wallet,
                          accent: "muted",
                        },
                      ]}
                      value={eventFilter}
                      onChange={(id) =>
                        onEventFilterChange(id as VehicleDetailEventFilter)
                      }
                      ariaLabel="Filtrar historial"
                    />
                  </div>

                  {expensesLoading ? (
                    <div className="mt-4 space-y-2">
                      <Skeleton className="h-12 w-full rounded-xl" />
                      <Skeleton className="h-12 w-full rounded-xl" />
                      <Skeleton className="h-12 w-full rounded-xl" />
                    </div>
                  ) : null}

                  {!expensesLoading && filteredEvents.length === 0 ? (
                    <p className="mt-6 text-sm text-muted-foreground">
                      Aún no hay movimientos registrados para este vehículo.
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
                          iconAccent={eventAccent(event.filter)}
                          amount={event.amount}
                          currency={event.currency}
                          dateLabel={event.dateLabel}
                          titleAccessory={
                            event.attachmentId ? (
                              <AttachmentButton
                                onClick={() =>
                                  onPreviewAttachment(event.attachmentId!)
                                }
                              />
                            ) : null
                          }
                        />
                      ))}
                    </div>
                  ) : null}
                </section>

                <aside className="space-y-4">
                  <RemindersCard
                    title="Documentos y vencimientos"
                    items={reminders}
                    emptyLabel="Sin vencimientos próximos."
                    footer={
                      <Link
                        href={`/vehicles/${vehicleId}/reminders`}
                        className="text-sm font-semibold text-primary hover:underline"
                      >
                        Ver todos los recordatorios
                      </Link>
                    }
                  />

                  <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
                    <h2 className="text-base font-semibold text-foreground">
                      Próximo servicio
                    </h2>
                    {nextServiceProgress ? (
                      <div className="mt-3">
                        <ServiceProgress progress={nextServiceProgress} />
                      </div>
                    ) : nextServiceDueLabel ? (
                      <p className="mt-2 text-sm text-muted-foreground">
                        {nextServiceDueLabel}
                      </p>
                    ) : (
                      <p className="mt-2 text-sm text-muted-foreground">
                        Sin próximo servicio registrado.
                      </p>
                    )}
                  </section>
                </aside>
              </div>
            </>
          ) : null}
        </>
      ) : null}

      <Dialog
        open={deleteConfirmOpen}
        onOpenChange={onDeleteConfirmOpenChange}
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Eliminar vehículo</DialogTitle>
            <DialogDescription>
              El vehículo dejará de aparecer en tu lista (baja lógica). El
              historial de gastos e ingresos se conserva. Esta acción no se
              puede deshacer desde el portal.
            </DialogDescription>
          </DialogHeader>
          <DialogFooter className="gap-2 sm:gap-0">
            <Button
              type="button"
              variant="outline"
              disabled={deleteVehiclePending}
              onClick={() => onDeleteConfirmOpenChange(false)}
            >
              Cancelar
            </Button>
            <Button
              type="button"
              variant="destructive"
              className="gap-1.5"
              disabled={deleteVehiclePending}
              onClick={onConfirmDeleteVehicle}
            >
              <Trash2 className="size-4" aria-hidden />
              {deleteVehiclePending ? "Eliminando…" : "Eliminar"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
