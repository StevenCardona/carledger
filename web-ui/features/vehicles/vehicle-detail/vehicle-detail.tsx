"use client";

import { useCallback, useEffect, useMemo, useState, type JSX } from "react";
import { isAxiosError } from "axios";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useRouter } from "next/navigation";
import { parseAsStringLiteral, useQueryState } from "nuqs";
import { toast } from "sonner";

import { vehicleActionParser } from "@/features/vehicles/shared/constants/vehicle-action-parsers";
import {
  VEHICLE_ACTION_ADD_EXPENSE,
  VEHICLE_ACTION_ADD_FUEL,
  VEHICLE_ACTION_ADD_INCOME,
  VEHICLE_ACTION_QUERY_KEY,
} from "@/features/vehicles/shared/constants/vehicle-actions";
import { ExpenseForm } from "@/features/vehicles/capture/expense/expense-form";
import { FuelForm } from "@/features/vehicles/capture/fuel/fuel-form";
import { IncomeForm } from "@/features/vehicles/capture/income/income-form";
import { CompletePendingDialog } from "@/features/pendientes/components/complete-pending-dialog";
import { useUpcomingPendingItems } from "@/features/pendientes/hooks/use-upcoming-pending-items";
import { useVehiclePendingItems } from "@/features/pendientes/hooks/use-vehicle-pending-items";
import { completePendingItem } from "@/features/vehicles/shared/api/complete-pending-item";
import { deleteExpense } from "@/features/vehicles/shared/api/delete-expense";
import { deleteIncome } from "@/features/vehicles/shared/api/delete-income";
import {
  deleteVehicle,
  type VehicleRemovalReason,
} from "@/features/vehicles/shared/api/delete-vehicle";
import { getMovements } from "@/features/vehicles/shared/api/get-movements";
import { updateVehicleOdometer } from "@/features/vehicles/shared/api/update-vehicle-odometer";
import {
  DASHBOARD_QUERY_KEY,
  MOVEMENTS_QUERY_KEY,
  UPCOMING_PENDING_ITEMS_QUERY_KEY,
  VEHICLE_PENDING_ITEMS_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { useVehicleSummary } from "@/features/vehicles/shared/hooks/use-vehicle-summary";
import {
  colombiaParts,
  monthRange,
  todayColombiaIsoDate,
} from "@/features/vehicles/shared/lib/colombia-period";
import { invalidateVehicleQueries } from "@/features/vehicles/shared/lib/invalidate-vehicle-queries";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { useVehicleExpenses } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-expenses";
import { useVehicleFuelLogs } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-fuel-logs";
import { useVehicleIncomes } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-incomes";
import {
  ACTIVITY_TYPE_OPTIONS,
  fuelTypeLabel,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import type { IMovementApiItem } from "@/features/vehicles/shared/types/movement";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type { IVehicleFuelLogApiItem } from "@/features/vehicles/shared/types/vehicle-fuel-log";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import type {
  IVehicleApiDetail,
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  VehicleDetailEventFilter,
  VehicleDetailSectionId,
} from "@/features/vehicles/shared/types/vehicle-detail";
import {
  VehicleDetailView,
  type VehicleDetailStatus,
} from "@/features/vehicles/vehicle-detail/vehicle-detail.view";
import { FormDialog } from "@/shared/components/form-dialog";
import { vehicleUseLabel } from "@/shared/lib/glossary-labels";
import { APP_ROUTES } from "@/shared/layout/navigation";
import { ApiRequestError } from "@/lib/api/api-agent";

export interface IVehicleDetailProps {
  vehicleId: string;
}

const TAB_VALUES = [
  "resumen",
  "historial",
  "pendientes",
  "ficha",
] as const;

const tabParser = parseAsStringLiteral(TAB_VALUES).withDefault("resumen");

function activityLabel(activityType: string | null | undefined): string {
  if (!activityType) {
    return "Personal";
  }
  return (
    ACTIVITY_TYPE_OPTIONS.find((option) => option.value === activityType)
      ?.label ?? activityType
  );
}

function mapApiHeader(vehicle: IVehicleApiDetail): IVehicleDetailHeader {
  const use =
    vehicle.use ??
    (vehicle.currentActivity?.activityType &&
    vehicle.currentActivity.activityType !== "personal"
      ? "work"
      : "personal");
  return {
    id: vehicle.id,
    displayName: vehicle.displayName,
    plate: vehicle.plate,
    modelYear: vehicle.modelYear,
    currentOdometer: vehicle.currentOdometer,
    fuelTypeLabel: fuelTypeLabel(vehicle.fuelType),
    activityLabel: vehicleUseLabel(use),
    use,
    color: vehicle.color,
    statusLabel: vehicle.status === "active" ? "Activo" : vehicle.status,
    statusTone: vehicle.status === "active" ? "success" : "muted",
    verified: vehicle.verificationStatus === "verified",
    photoUrl: vehicle.photoUrl ?? null,
    profileCardDismissedAt: vehicle.profileCardDismissedAt ?? null,
  };
}

/**
 * Smart vehicle detail: summary, movements, pendientes, ficha.
 */
export function VehicleDetail({ vehicleId }: IVehicleDetailProps): JSX.Element {
  const router = useRouter();
  const queryClient = useQueryClient();
  const query = useVehicleDetail(vehicleId, true);
  const expensesQuery = useVehicleExpenses(vehicleId, true);
  const incomesQuery = useVehicleIncomes(vehicleId, true);
  const fuelLogsQuery = useVehicleFuelLogs(vehicleId, true);
  const upcomingQuery = useUpcomingPendingItems(vehicleId, 3, true);
  const pendingItemsQuery = useVehiclePendingItems(vehicleId, true);

  const currentMonthRange = useMemo(() => {
    const parts = colombiaParts();
    return monthRange(parts.year, parts.month);
  }, []);

  const summaryQuery = useVehicleSummary(
    vehicleId,
    currentMonthRange.from,
    currentMonthRange.to,
    true,
  );

  const [tab, setTab] = useQueryState("tab", tabParser);
  const [eventFilter, setEventFilter] =
    useState<VehicleDetailEventFilter>("all");
  const [status, setStatus] = useState<VehicleDetailStatus>("loading");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [editingExpense, setEditingExpense] =
    useState<IVehicleExpenseApiItem | null>(null);
  const [editingIncome, setEditingIncome] =
    useState<IVehicleIncomeApiItem | null>(null);
  const [editingFuel, setEditingFuel] =
    useState<IVehicleFuelLogApiItem | null>(null);
  const [deleteConfirmOpen, setDeleteConfirmOpen] = useState(false);
  const [removalReason, setRemovalReason] = useState<VehicleRemovalReason | "">(
    "",
  );
  const [odometerDialogOpen, setOdometerDialogOpen] = useState(false);
  const [odometerDraft, setOdometerDraft] = useState("");
  const [completeTarget, setCompleteTarget] =
    useState<IPendingItemApiItem | null>(null);
  const [movementsCursor, setMovementsCursor] = useState<string | null>(null);
  const [movementsAcc, setMovementsAcc] = useState<IMovementApiItem[]>([]);

  const movementsQuery = useQuery({
    queryKey: [
      ...MOVEMENTS_QUERY_KEY,
      vehicleId,
      eventFilter,
      movementsCursor ?? "first",
    ],
    queryFn: () =>
      getMovements({
        vehicleId,
        type: eventFilter === "all" ? "all" : eventFilter,
        limit: 20,
        cursor: movementsCursor,
      }),
  });

  useEffect(() => {
    setMovementsCursor(null);
    setMovementsAcc([]);
  }, [vehicleId, eventFilter]);

  useEffect(() => {
    if (!movementsQuery.data) {
      return;
    }
    setMovementsAcc((prev) => {
      if (!movementsCursor) {
        return [...movementsQuery.data.items];
      }
      const seen = new Set(prev.map((item) => `${item.kind}:${item.id}`));
      const next = movementsQuery.data.items.filter(
        (item) => !seen.has(`${item.kind}:${item.id}`),
      );
      return [...prev, ...next];
    });
  }, [movementsQuery.data, movementsCursor]);

  const header = useMemo(
    () => (query.data ? mapApiHeader(query.data) : null),
    [query.data],
  );

  const metrics = useMemo((): IVehicleDetailMetrics => {
    const periodSummary = summaryQuery.data;
    const embedded = query.data?.monthSummary;
    const use =
      query.data?.use ??
      (query.data?.currentActivity?.activityType !== "personal"
        ? "work"
        : "personal");
    const incomes = periodSummary?.totalIncomes ?? embedded?.totalIncomes ?? 0;
    const expenses =
      periodSummary?.totalExpenses ?? embedded?.totalExpenses ?? 0;
    const resultKind =
      embedded?.resultKind ??
      (use === "work" ? "profit" : incomes > 0 ? "netCost" : null);
    const result =
      embedded?.result ??
      (resultKind === "profit"
        ? incomes - expenses
        : resultKind === "netCost"
          ? expenses - incomes
          : null);
    const displayMode =
      use === "work" ? "work" : incomes > 0 ? "withIncome" : "personal";

    return {
      displayMode,
      monthExpense: expenses,
      monthExpenseTrendLabel: "",
      monthIncome: incomes,
      monthIncomeTrendLabel: "",
      monthResult: result,
      resultKind,
      monthResultTrendLabel: "",
      costPerKm: periodSummary?.costPerKm ?? embedded?.costPerKm ?? null,
      kmDriven: periodSummary?.kmDriven ?? 0,
      consumptionKmPerGallon:
        periodSummary?.fuelConsumptionKmPerGallon ?? null,
      currency:
        periodSummary?.currency ?? embedded?.currency ?? "COP",
    };
  }, [query.data, summaryQuery.data]);

  useEffect(() => {
    if (query.isLoading || (query.isFetching && !query.data)) {
      setStatus("loading");
      return;
    }
    if (query.isError) {
      const notFound =
        isAxiosError(query.error) && query.error.response?.status === 404;
      if (notFound) {
        setStatus("not_found");
        return;
      }
      if (!autoRetryDone) {
        setStatus("error_retry");
        setErrorMessage(
          query.error instanceof Error
            ? query.error.message
            : "Reintentando automáticamente…",
        );
        const timer = window.setTimeout(() => {
          setAutoRetryDone(true);
          void query.refetch();
        }, 900);
        return () => window.clearTimeout(timer);
      }
      setStatus("error");
      setErrorMessage(
        query.error instanceof Error
          ? query.error.message
          : "No se pudo cargar el vehículo.",
      );
      return;
    }
    if (query.isSuccess) {
      setAutoRetryDone(false);
      setStatus("success");
      setErrorMessage(undefined);
    }
  }, [autoRetryDone, query]);

  const invalidateAll = useCallback(async () => {
    await invalidateVehicleQueries(queryClient, [
      MOVEMENTS_QUERY_KEY,
      UPCOMING_PENDING_ITEMS_QUERY_KEY,
      VEHICLE_PENDING_ITEMS_QUERY_KEY,
      DASHBOARD_QUERY_KEY,
    ]);
  }, [queryClient]);

  const deleteExpenseMutation = useMutation({
    mutationFn: deleteExpense,
    onSuccess: async () => {
      toast.success("Movimiento eliminado");
      await invalidateAll();
    },
    onError: (error) => {
      toast.error(
        error instanceof Error ? error.message : "No se pudo eliminar.",
      );
    },
  });

  const deleteIncomeMutation = useMutation({
    mutationFn: deleteIncome,
    onSuccess: async () => {
      toast.success("Movimiento eliminado");
      await invalidateAll();
    },
    onError: (error) => {
      toast.error(
        error instanceof Error ? error.message : "No se pudo eliminar.",
      );
    },
  });

  const deleteVehicleMutation = useMutation({
    mutationFn: (reason: VehicleRemovalReason) =>
      deleteVehicle(vehicleId, reason),
    onSuccess: async () => {
      toast.success("Listo. El vehículo se quitó de tu lista.");
      await queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY });
      setDeleteConfirmOpen(false);
      router.push(APP_ROUTES.vehicles);
    },
    onError: (error) => {
      toast.error(
        error instanceof Error
          ? error.message
          : "No se pudo quitar el vehículo.",
      );
    },
  });

  const odometerMutation = useMutation({
    mutationFn: (odometerKm: number) =>
      updateVehicleOdometer(vehicleId, {
        odometerKm,
        date: todayColombiaIsoDate(),
      }),
    onSuccess: async () => {
      toast.success("Kilometraje actualizado");
      setOdometerDialogOpen(false);
      await invalidateAll();
    },
    onError: (error) => {
      if (
        error instanceof ApiRequestError &&
        error.code === "ODOMETER_REGRESSION"
      ) {
        toast.error(
          `El kilometraje no puede ser menor a ${query.data?.currentOdometer.toLocaleString("es-CO")} km, el último que registraste.`,
        );
        return;
      }
      toast.error(
        error instanceof Error
          ? error.message
          : "No se pudo actualizar el kilometraje.",
      );
    },
  });

  const completeMutation = useMutation({
    mutationFn: (args: {
      id: string;
      amount: number | null;
      date: string;
      odometerKm: number | null;
    }) =>
      completePendingItem(args.id, {
        amount: args.amount,
        date: args.date,
        odometerKm: args.odometerKm,
      }),
    onSuccess: async () => {
      toast.success("Pendiente marcado como hecho");
      setCompleteTarget(null);
      await invalidateAll();
    },
    onError: (error) => {
      toast.error(
        error instanceof Error
          ? error.message
          : "No se pudo completar el pendiente.",
      );
    },
  });

  const [action, setAction] = useQueryState(
    VEHICLE_ACTION_QUERY_KEY,
    vehicleActionParser,
  );

  const closeAction = useCallback(() => {
    void setAction(null);
  }, [setAction]);

  function onEditMovement(movement: IMovementApiItem): void {
    if (movement.kind === "income") {
      const income = (incomesQuery.data ?? []).find(
        (item) => item.id === movement.id,
      );
      if (income) {
        setEditingIncome(income);
      }
      return;
    }
    if (movement.kind === "fuel") {
      const fuel = (fuelLogsQuery.data ?? []).find(
        (item) => item.id === movement.id,
      );
      if (fuel) {
        setEditingFuel(fuel);
      }
      return;
    }
    const expense = (expensesQuery.data ?? []).find(
      (item) => item.id === movement.id,
    );
    if (expense) {
      setEditingExpense(expense);
    }
  }

  function onDeleteMovement(movement: IMovementApiItem): void {
    if (movement.kind === "income") {
      deleteIncomeMutation.mutate(movement.id);
      return;
    }
    const expenseId =
      movement.kind === "fuel" ? movement.expenseId ?? movement.id : movement.id;
    deleteExpenseMutation.mutate(expenseId);
  }

  const ficha = query.data
    ? {
        plate: query.data.plate,
        makeModel: `${query.data.makeName} ${query.data.modelName}`.trim(),
        year: query.data.modelYear,
        color: query.data.color?.trim() || "—",
        fuel: fuelTypeLabel(query.data.fuelType),
        vin: query.data.vin ?? "",
        use: header?.activityLabel ?? "Personal",
        registrationCityId: query.data.registrationCityId ?? null,
        vehicleClassId: query.data.vehicleClassId ?? null,
      }
    : null;

  const profileCard = query.data
    ? {
        dismissedAt: query.data.profileCardDismissedAt ?? null,
        photoUrl: query.data.photoUrl ?? null,
        color: query.data.color ?? null,
        fuelType: query.data.fuelType ?? null,
        pendingItems: pendingItemsQuery.data ?? [],
      }
    : null;

  return (
    <>
      <VehicleDetailView
        status={status}
        vehicleId={vehicleId}
        header={header}
        metrics={metrics}
        activeSection={tab}
        onSectionChange={(id) => {
          void setTab(id);
        }}
        eventFilter={eventFilter}
        onEventFilterChange={setEventFilter}
        movements={movementsAcc}
        movementsLoading={movementsQuery.isLoading && movementsAcc.length === 0}
        hasMoreMovements={Boolean(movementsQuery.data?.nextCursor)}
        onLoadMoreMovements={() => {
          if (movementsQuery.data?.nextCursor) {
            setMovementsCursor(movementsQuery.data.nextCursor);
          }
        }}
        pendingPreview={upcomingQuery.data ?? []}
        onCompletePending={(id) => {
          const item = (upcomingQuery.data ?? []).find((row) => row.id === id);
          if (item) {
            setCompleteTarget(item);
          }
        }}
        onRetry={() => {
          setAutoRetryDone(false);
          void query.refetch();
          void summaryQuery.refetch();
          void movementsQuery.refetch();
          void upcomingQuery.refetch();
        }}
        errorMessage={errorMessage}
        onEditMovement={onEditMovement}
        onDeleteMovement={onDeleteMovement}
        deleteConfirmOpen={deleteConfirmOpen}
        onDeleteConfirmOpenChange={setDeleteConfirmOpen}
        removalReason={removalReason}
        onRemovalReasonChange={setRemovalReason}
        onConfirmDeleteVehicle={() => {
          if (removalReason) {
            deleteVehicleMutation.mutate(removalReason);
          }
        }}
        deleteVehiclePending={deleteVehicleMutation.isPending}
        odometerDialogOpen={odometerDialogOpen}
        onOdometerDialogOpenChange={(open) => {
          setOdometerDialogOpen(open);
          if (open) {
            setOdometerDraft(String(query.data?.currentOdometer ?? 0));
          }
        }}
        odometerDraft={odometerDraft}
        onOdometerDraftChange={setOdometerDraft}
        onConfirmOdometer={() => {
          const value = Number(odometerDraft);
          if (!Number.isInteger(value) || value < 0) {
            toast.error("Ingresa un kilometraje válido.");
            return;
          }
          odometerMutation.mutate(value);
        }}
        odometerPending={odometerMutation.isPending}
        profileCard={profileCard}
        ficha={ficha}
      />

      <FormDialog
        open={action === VEHICLE_ACTION_ADD_EXPENSE}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <ExpenseForm vehicleId={vehicleId} onClose={closeAction} />
      </FormDialog>

      <FormDialog
        open={action === VEHICLE_ACTION_ADD_FUEL}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <FuelForm vehicleId={vehicleId} onClose={closeAction} />
      </FormDialog>

      <FormDialog
        open={action === VEHICLE_ACTION_ADD_INCOME}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <IncomeForm vehicleId={vehicleId} onClose={closeAction} />
      </FormDialog>

      <FormDialog
        open={Boolean(editingExpense)}
        onOpenChange={(open) => {
          if (!open) {
            setEditingExpense(null);
          }
        }}
      >
        {editingExpense ? (
          <ExpenseForm
            vehicleId={vehicleId}
            initialExpense={editingExpense}
            onClose={() => setEditingExpense(null)}
          />
        ) : null}
      </FormDialog>

      <FormDialog
        open={Boolean(editingIncome)}
        onOpenChange={(open) => {
          if (!open) {
            setEditingIncome(null);
          }
        }}
      >
        {editingIncome ? (
          <IncomeForm
            vehicleId={vehicleId}
            initialIncome={editingIncome}
            onClose={() => setEditingIncome(null)}
          />
        ) : null}
      </FormDialog>

      <FormDialog
        open={Boolean(editingFuel)}
        onOpenChange={(open) => {
          if (!open) {
            setEditingFuel(null);
          }
        }}
      >
        {editingFuel ? (
          <FuelForm
            vehicleId={vehicleId}
            initialFuelLog={editingFuel}
            onClose={() => setEditingFuel(null)}
          />
        ) : null}
      </FormDialog>

      <CompletePendingDialog
        open={Boolean(completeTarget)}
        title={completeTarget?.displayTitle ?? ""}
        estimatedAmount={completeTarget?.estimatedAmount ?? null}
        currentOdometer={query.data?.currentOdometer ?? 0}
        isSubmitting={completeMutation.isPending}
        onOpenChange={(open) => {
          if (!open) {
            setCompleteTarget(null);
          }
        }}
        onSave={(values) => {
          if (!completeTarget) {
            return;
          }
          completeMutation.mutate({ id: completeTarget.id, ...values });
        }}
        onSkipAmount={(values) => {
          if (!completeTarget) {
            return;
          }
          completeMutation.mutate({
            id: completeTarget.id,
            amount: null,
            ...values,
          });
        }}
      />
    </>
  );
}
