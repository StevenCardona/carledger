"use client";

import type { JSX } from "react";
import Link from "next/link";
import {
  AlertTriangle,
  Banknote,
  ClipboardList,
  Droplets,
  FileText,
  LayoutDashboard,
  LayoutList,
  Plus,
  TrendingDown,
  TrendingUp,
  Wallet,
} from "lucide-react";

import { CompletaTuFichaCard } from "@/features/vehicles/vehicle-detail/components/completa-tu-ficha-card";
import { EfficiencyMetricsCard } from "@/features/vehicles/vehicle-detail/components/efficiency-metrics-card";
import { RegulatoryStatusSection } from "@/features/vehicles/vehicle-detail/components/regulatory-status-section";
import { SectionTabs } from "@/features/vehicles/vehicle-detail/components/section-tabs";
import { VehicleAnnualCostCard } from "@/features/vehicles/vehicle-detail/components/vehicle-annual-cost-card";
import { VehicleDetailHeader } from "@/features/vehicles/vehicle-detail/components/vehicle-detail-header";
import { VehicleEventsSection } from "@/features/vehicles/vehicle-detail/components/vehicle-events-section";
import { VehicleExpansionShells } from "@/features/vehicles/vehicle-detail/components/vehicle-expansion-shells";
import { VehicleIncomeSchedulesSection } from "@/features/vehicles/vehicle-detail/components/vehicle-income-schedules-section";
import { VehicleMembersSection } from "@/features/vehicles/vehicle-detail/components/vehicle-members-section";
import { VehiclePoliciesSection } from "@/features/vehicles/vehicle-detail/components/vehicle-policies-section";
import { PendientesScreen } from "@/features/pendientes/pendientes-screen";
import type {
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  VehicleDetailEventFilter,
  VehicleDetailSectionId,
} from "@/features/vehicles/shared/types/vehicle-detail";
import type { IMovementApiItem } from "@/features/vehicles/shared/types/movement";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import {
  VEHICLE_ACTION_ADD_EXPENSE,
  VEHICLE_ACTION_ADD_FUEL,
  VEHICLE_ACTION_ADD_INCOME,
  vehicleDetailHref,
} from "@/features/vehicles/shared/constants/vehicle-actions";
import { mapPendingItemToRow } from "@/features/vehicles/shared/lib/map-pending-item";
import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import { FilterChips } from "@/shared/components/filter-chips";
import { MetricCard } from "@/shared/components/metric-card";
import {
  PendientesCard,
  PendientesLinkFooter,
} from "@/shared/components/pendientes-card";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { TransactionRow } from "@/shared/components/transaction-row";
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
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { formatIsoDateEsCO } from "@/shared/lib/format-es-co";
import { resultKindLabel } from "@/shared/lib/glossary-labels";
import { FieldLabel } from "@/shared/components/field-label";
import { APP_ROUTES } from "@/shared/layout/navigation";

export type VehicleDetailStatus =
  | "loading"
  | "success"
  | "error_retry"
  | "error"
  | "not_found";

export type VehicleRemovalReason = "sold" | "no_longer" | "mistake";

export interface IVehicleDetailViewProps {
  status: VehicleDetailStatus;
  vehicleId: string;
  header: IVehicleDetailHeader | null;
  metrics: IVehicleDetailMetrics;
  activeSection: VehicleDetailSectionId;
  onSectionChange: (id: VehicleDetailSectionId) => void;
  eventFilter: VehicleDetailEventFilter;
  onEventFilterChange: (id: VehicleDetailEventFilter) => void;
  movements: readonly IMovementApiItem[];
  movementsLoading: boolean;
  onLoadMoreMovements?: () => void;
  hasMoreMovements?: boolean;
  pendingPreview: readonly IPendingItemApiItem[];
  onCompletePending: (id: string) => void;
  onRetry: () => void;
  errorMessage?: string;
  onEditMovement: (movement: IMovementApiItem) => void;
  onDeleteMovement: (movement: IMovementApiItem) => void;
  deleteConfirmOpen: boolean;
  onDeleteConfirmOpenChange: (open: boolean) => void;
  removalReason: VehicleRemovalReason | "";
  onRemovalReasonChange: (reason: VehicleRemovalReason) => void;
  onConfirmDeleteVehicle: () => void;
  deleteVehiclePending: boolean;
  odometerDialogOpen: boolean;
  onOdometerDialogOpenChange: (open: boolean) => void;
  odometerDraft: string;
  onOdometerDraftChange: (value: string) => void;
  onConfirmOdometer: () => void;
  odometerPending: boolean;
  profileCard: {
    dismissedAt: string | null;
    photoUrl: string | null;
    color: string | null;
    fuelType: string | null;
    pendingItems: readonly IPendingItemApiItem[];
  } | null;
  ficha: {
    plate: string;
    makeModel: string;
    year: number;
    color: string;
    fuel: string;
    vin: string;
    use: string;
    registrationCityId: string | null;
    vehicleClassId: string | null;
  } | null;
}

function MetricsRow({ metrics }: { metrics: IVehicleDetailMetrics }): JSX.Element {
  const showIncomes =
    metrics.displayMode === "work" || metrics.displayMode === "withIncome";
  const showResult =
    metrics.displayMode === "work" || metrics.displayMode === "withIncome";
  const resultTitle =
    resultKindLabel(metrics.resultKind, metrics.monthResult) ||
    (metrics.displayMode === "withIncome" ? "Costo neto" : "Ganancia");
  const resultTone =
    metrics.monthResult == null
      ? "default"
      : metrics.resultKind === "profit"
        ? metrics.monthResult >= 0
          ? "success"
          : "destructive"
        : "default";

  return (
    <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
      <MetricCard
        label="Gasto"
        icon={Wallet}
        amount={metrics.monthExpense}
        currency={metrics.currency}
        footer={
          <span className="text-muted-foreground">
            {metrics.monthExpenseTrendLabel}
          </span>
        }
      />
      {showIncomes ? (
        <MetricCard
          label="Ingreso"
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
      ) : null}
      {showResult ? (
        <MetricCard
          label={resultTitle}
          icon={
            (metrics.monthResult ?? 0) >= 0 ? TrendingUp : TrendingDown
          }
          amount={metrics.monthResult}
          currency={metrics.currency}
          tone={resultTone}
          footer={
            <span className="text-muted-foreground">
              {metrics.monthResultTrendLabel}
            </span>
          }
        />
      ) : null}
      <EfficiencyMetricsCard
        costPerKm={metrics.costPerKm}
        consumptionKmPerGallon={metrics.consumptionKmPerGallon}
        currency={metrics.currency}
      />
    </div>
  );
}

/**
 * Presentational vehicle detail: Resumen | Historial | Pendientes | Ficha.
 */
export function VehicleDetailView({
  status,
  vehicleId,
  header,
  metrics,
  activeSection,
  onSectionChange,
  eventFilter,
  onEventFilterChange,
  movements,
  movementsLoading,
  onLoadMoreMovements,
  hasMoreMovements,
  pendingPreview,
  onCompletePending,
  onRetry,
  errorMessage,
  onEditMovement,
  onDeleteMovement,
  deleteConfirmOpen,
  onDeleteConfirmOpenChange,
  removalReason,
  onRemovalReasonChange,
  onConfirmDeleteVehicle,
  deleteVehiclePending,
  odometerDialogOpen,
  onOdometerDialogOpenChange,
  odometerDraft,
  onOdometerDraftChange,
  onConfirmOdometer,
  odometerPending,
  profileCard,
  ficha,
}: IVehicleDetailViewProps): JSX.Element {
  const breadcrumbName = header?.displayName ?? "Vehículo";
  const editHref = `${APP_ROUTES.vehicles}/${vehicleId}/edit`;
  const expenseHref = vehicleDetailHref(vehicleId, VEHICLE_ACTION_ADD_EXPENSE);
  const fuelHref = vehicleDetailHref(vehicleId, VEHICLE_ACTION_ADD_FUEL);
  const incomeHref = vehicleDetailHref(vehicleId, VEHICLE_ACTION_ADD_INCOME);

  const pendingRows = pendingPreview.map((item) => {
    const row = mapPendingItemToRow(item);
    return {
      id: row.id,
      title: row.title,
      dueLabel: row.dueLabel,
      statusLabel: row.statusLabel,
      urgency: row.urgency,
    };
  });

  const filteredMovements =
    eventFilter === "all"
      ? movements
      : movements.filter((item) => item.kind === eventFilter);

  const sectionOptions = [
    { id: "resumen" as const, label: "Resumen", icon: LayoutDashboard },
    { id: "historial" as const, label: "Historial", icon: LayoutList },
    { id: "pendientes" as const, label: "Pendientes", icon: ClipboardList },
    { id: "ficha" as const, label: "Ficha", icon: FileText },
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

      {status === "loading" ? (
        <div className="space-y-6">
          <Skeleton className="h-36 rounded-2xl" />
          <Skeleton className="h-14 w-full rounded-xl" />
        </div>
      ) : null}

      {status === "not_found" ? (
        <div className="flex flex-col items-center justify-center gap-4 rounded-2xl bg-surface-card px-6 py-16 text-center shadow-sm ring-1 ring-border/60">
          <AlertTriangle className="size-10 text-warning" aria-hidden />
          <p className="text-lg font-semibold">Vehículo no encontrado</p>
          <Button asChild variant="outline">
            <Link href={APP_ROUTES.vehicles}>Volver a la lista</Link>
          </Button>
        </div>
      ) : null}

      {status === "error_retry" || status === "error" ? (
        <QueryErrorState
          title="No pudimos cargar el vehículo"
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

      {status === "success" ? (
        <>
          {header ? (
            <VehicleDetailHeader
              header={header}
              editHref={editHref}
              onUpdateOdometer={() => onOdometerDialogOpenChange(true)}
              onRemove={() => onDeleteConfirmOpenChange(true)}
            />
          ) : null}

          <div className="flex flex-col gap-2 sm:flex-row sm:flex-wrap">
            <Button asChild size="lg" className="min-h-11 gap-1.5">
              <Link href={expenseHref}>
                <Plus className="size-4" aria-hidden />
                Registrar gasto
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              className="min-h-11 gap-1.5 bg-warning text-white hover:bg-warning/90"
            >
              <Link href={fuelHref}>
                <Droplets className="size-4" aria-hidden />
                Registrar tanqueo
              </Link>
            </Button>
            <Button
              asChild
              size="lg"
              className="min-h-11 gap-1.5 bg-success text-white hover:bg-success/90"
            >
              <Link href={incomeHref}>
                <Banknote className="size-4" aria-hidden />
                Registrar ingreso
              </Link>
            </Button>
          </div>

          <SectionTabs
            options={sectionOptions}
            value={activeSection}
            onChange={(id) => onSectionChange(id as VehicleDetailSectionId)}
          />

          {activeSection === "resumen" ? (
            <div className="space-y-6">
              {profileCard ? (
                <CompletaTuFichaCard
                  vehicleId={vehicleId}
                  profileCardDismissedAt={profileCard.dismissedAt}
                  photoUrl={profileCard.photoUrl}
                  color={profileCard.color}
                  fuelType={profileCard.fuelType}
                  pendingItems={profileCard.pendingItems}
                  editHref={editHref}
                />
              ) : null}
              <MetricsRow metrics={metrics} />
              <VehicleAnnualCostCard vehicleId={vehicleId} />
              <div className="grid gap-4 lg:grid-cols-2">
                <PendientesCard
                  title="Pendientes"
                  items={pendingRows}
                  emptyLabel="No tienes pendientes. Agrega el vencimiento de tu SOAT."
                  showComplete
                  onComplete={onCompletePending}
                  footer={
                    <PendientesLinkFooter
                      href={`/vehicles/${vehicleId}?tab=pendientes`}
                      label="Ver todos →"
                    />
                  }
                />
                <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60">
                  <div className="flex items-center justify-between">
                    <h2 className="text-base font-semibold">
                      Últimos movimientos
                    </h2>
                    <button
                      type="button"
                      className="text-sm font-semibold text-primary hover:underline"
                      onClick={() => onSectionChange("historial")}
                    >
                      Ver historial →
                    </button>
                  </div>
                  <ul className="mt-3 space-y-1">
                    {movements.slice(0, 5).map((movement) => {
                      const style = resolveExpenseCategoryStyle(
                        movement.categoryCode ?? movement.kind,
                      );
                      return (
                        <TransactionRow
                          key={`${movement.kind}-${movement.id}`}
                          icon={style.icon}
                          iconAccent={
                            movement.kind === "income"
                              ? "success"
                              : style.iconAccent
                          }
                          title={movement.title}
                          amount={movement.signedAmount}
                          dateLabel={formatIsoDateEsCO(movement.date)}
                        />
                      );
                    })}
                    {movements.length === 0 ? (
                      <li className="py-4 text-sm text-muted-foreground">
                        Todavía no hay movimientos en este periodo.
                      </li>
                    ) : null}
                  </ul>
                </section>
              </div>
            </div>
          ) : null}

          {activeSection === "historial" ? (
            <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
              <FilterChips
                options={[
                  { id: "all", label: "Todos" },
                  { id: "expense", label: "Gastos" },
                  { id: "fuel", label: "Combustible" },
                  { id: "income", label: "Ingresos" },
                ]}
                value={eventFilter}
                onChange={(id) =>
                  onEventFilterChange(id as VehicleDetailEventFilter)
                }
                ariaLabel="Filtrar historial"
              />
              {movementsLoading ? (
                <div className="mt-4 space-y-2">
                  <Skeleton className="h-12 w-full rounded-xl" />
                  <Skeleton className="h-12 w-full rounded-xl" />
                </div>
              ) : null}
              {!movementsLoading && filteredMovements.length === 0 ? (
                <p className="mt-6 text-sm text-muted-foreground">
                  Todavía no hay movimientos en este periodo. Registra tu
                  primer tanqueo o gasto.
                </p>
              ) : null}
              <div className="mt-2">
                {filteredMovements.map((movement) => {
                  const style = resolveExpenseCategoryStyle(
                    movement.categoryCode ?? movement.kind,
                  );
                  return (
                    <TransactionRow
                      key={`${movement.kind}-${movement.id}`}
                      icon={style.icon}
                      iconAccent={
                        movement.kind === "income"
                          ? "success"
                          : style.iconAccent
                      }
                      title={movement.title}
                      amount={movement.signedAmount}
                      dateLabel={formatIsoDateEsCO(movement.date)}
                      actions={
                        <div className="flex gap-2">
                          <button
                            type="button"
                            className="text-xs font-semibold text-primary"
                            onClick={() => onEditMovement(movement)}
                          >
                            Editar
                          </button>
                          <button
                            type="button"
                            className="text-xs font-semibold text-destructive"
                            onClick={() => {
                              if (
                                window.confirm(
                                  "¿Eliminar este movimiento?",
                                )
                              ) {
                                onDeleteMovement(movement);
                              }
                            }}
                          >
                            Eliminar
                          </button>
                        </div>
                      }
                    />
                  );
                })}
              </div>
              {hasMoreMovements && onLoadMoreMovements ? (
                <div className="mt-4 flex justify-center">
                  <Button
                    type="button"
                    variant="outline"
                    className="min-h-11"
                    onClick={onLoadMoreMovements}
                  >
                    Cargar más
                  </Button>
                </div>
              ) : null}
            </section>
          ) : null}

          {activeSection === "pendientes" ? (
            <PendientesScreen lockedVehicleId={vehicleId} />
          ) : null}

          {activeSection === "ficha" && ficha ? (
            <div className="space-y-4">
              <section className="space-y-4 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
                <h2 className="text-base font-semibold">Datos del vehículo</h2>
                <dl className="grid gap-3 sm:grid-cols-2">
                  <div>
                    <dt className="text-xs text-muted-foreground">Placa</dt>
                    <dd className="font-medium">{ficha.plate}</dd>
                  </div>
                  <div>
                    <dt className="text-xs text-muted-foreground">
                      Marca y modelo
                    </dt>
                    <dd className="font-medium">{ficha.makeModel}</dd>
                  </div>
                  <div>
                    <dt className="text-xs text-muted-foreground">Año</dt>
                    <dd className="font-medium">{ficha.year}</dd>
                  </div>
                  <div>
                    <dt className="text-xs text-muted-foreground">Color</dt>
                    <dd className="font-medium">{ficha.color}</dd>
                  </div>
                  <div>
                    <dt className="text-xs text-muted-foreground">Combustible</dt>
                    <dd className="font-medium">{ficha.fuel}</dd>
                  </div>
                  <div>
                    <dt className="text-xs text-muted-foreground">Uso</dt>
                    <dd className="font-medium">{ficha.use}</dd>
                  </div>
                  <div className="sm:col-span-2">
                    <dt className="text-xs text-muted-foreground">VIN</dt>
                    <dd className="font-medium">{ficha.vin || "—"}</dd>
                  </div>
                </dl>
                <Button asChild variant="outline" className="min-h-11">
                  <Link href={editHref}>Editar ficha</Link>
                </Button>
              </section>

              <RegulatoryStatusSection
                vehicleId={vehicleId}
                plate={ficha.plate}
                registrationCityId={ficha.registrationCityId}
                vehicleClassId={ficha.vehicleClassId}
              />

              <VehicleMembersSection vehicleId={vehicleId} />

              <VehiclePoliciesSection vehicleId={vehicleId} />

              <VehicleEventsSection vehicleId={vehicleId} />

              <VehicleIncomeSchedulesSection vehicleId={vehicleId} />

              <VehicleExpansionShells />
            </div>
          ) : null}
        </>
      ) : null}

      <Dialog
        open={deleteConfirmOpen}
        onOpenChange={onDeleteConfirmOpenChange}
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Quitar vehículo</DialogTitle>
            <DialogDescription>
              Elige un motivo. El vehículo dejará de aparecer en tu lista.
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-2 py-2">
            {(
              [
                { id: "sold", label: "Lo vendí" },
                { id: "no_longer", label: "Ya no lo tengo" },
                { id: "mistake", label: "Lo creé por error" },
              ] as const
            ).map((option) => (
              <label
                key={option.id}
                className="flex min-h-11 cursor-pointer items-center gap-2 rounded-lg px-2 hover:bg-muted"
              >
                <input
                  type="radio"
                  name="removal-reason"
                  checked={removalReason === option.id}
                  onChange={() => onRemovalReasonChange(option.id)}
                />
                <span className="text-sm">{option.label}</span>
              </label>
            ))}
          </div>
          <DialogFooter>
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
              disabled={deleteVehiclePending || !removalReason}
              onClick={onConfirmDeleteVehicle}
            >
              {deleteVehiclePending ? "Quitando…" : "Quitar vehículo"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <Dialog
        open={odometerDialogOpen}
        onOpenChange={onOdometerDialogOpenChange}
      >
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Actualizar kilometraje</DialogTitle>
            <DialogDescription>
              ¿Cuántos km tiene hoy?
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-1.5 py-2">
            <FieldLabel htmlFor="odometer-update" required>
              Kilometraje
            </FieldLabel>
            <input
              id="odometer-update"
              type="number"
              inputMode="numeric"
              min={0}
              className={formFieldClassName}
              value={odometerDraft}
              onChange={(event) => onOdometerDraftChange(event.target.value)}
              disabled={odometerPending}
            />
          </div>
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              disabled={odometerPending}
              onClick={() => onOdometerDialogOpenChange(false)}
            >
              Cancelar
            </Button>
            <Button
              type="button"
              disabled={odometerPending}
              onClick={onConfirmOdometer}
            >
              {odometerPending ? "Guardando…" : "Guardar"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
