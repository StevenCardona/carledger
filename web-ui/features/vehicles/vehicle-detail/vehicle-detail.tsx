"use client";

import { useCallback, useEffect, useMemo, useState, type JSX } from "react";
import { isAxiosError } from "axios";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Banknote } from "lucide-react";
import { useRouter } from "next/navigation";
import { useQueryState } from "nuqs";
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
import { deleteExpense } from "@/features/vehicles/shared/api/delete-expense";
import { deleteIncome } from "@/features/vehicles/shared/api/delete-income";
import { deleteVehicle } from "@/features/vehicles/shared/api/delete-vehicle";
import {
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_EXPENSES_QUERY_KEY,
  VEHICLE_FUEL_LOGS_QUERY_KEY,
  VEHICLE_INCOMES_QUERY_KEY,
  VEHICLE_SUMMARY_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { useVehicleSummary } from "@/features/vehicles/shared/hooks/use-vehicle-summary";
import { resolveExpenseCategoryStyle } from "@/features/vehicles/shared/lib/expense-category-style";
import {
  colombiaParts,
  monthRange,
} from "@/features/vehicles/shared/lib/colombia-period";
import { mapReminderToRow } from "@/features/vehicles/shared/lib/map-reminder-to-row";
import { useVehicleReminders } from "@/features/vehicles/reminders/hooks/use-vehicle-reminders";
import { AttachmentPreviewDialog } from "@/features/vehicles/vehicle-detail/components/attachment-preview-dialog";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { useVehicleExpenses } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-expenses";
import { useVehicleFuelLogs } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-fuel-logs";
import { useVehicleIncomes } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-incomes";
import { INCOME_PERIOD_OPTIONS } from "@/features/vehicles/capture/income/types/income-form-schema";
import { REMINDER_TYPE_OPTIONS } from "@/features/vehicles/reminders/types/reminder-form-schema";
import {
  ACTIVITY_TYPE_OPTIONS,
  fuelTypeLabel,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import type { IVehicleReminderApiItem } from "@/features/vehicles/shared/types/vehicle-reminder";
import type {
  IServiceProgress,
  IVehicleDetailEvent,
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  IVehicleApiDetail,
  VehicleDetailEventFilter,
  VehicleDetailSectionId,
} from "@/features/vehicles/shared/types/vehicle-detail";
import {
  VehicleDetailView,
  type VehicleDetailStatus,
} from "@/features/vehicles/vehicle-detail/vehicle-detail.view";
import {
  Dialog,
  DialogContent,
} from "@/shared/components/ui/dialog";
import { APP_ROUTES } from "@/shared/layout/navigation";

export interface IVehicleDetailProps {
  vehicleId: string;
}

function activityLabel(activityType: string | null | undefined): string {
  if (!activityType) {
    return "Sin actividad";
  }
  return (
    ACTIVITY_TYPE_OPTIONS.find((option) => option.value === activityType)
      ?.label ?? activityType
  );
}

function mapApiHeader(vehicle: IVehicleApiDetail): IVehicleDetailHeader {
  return {
    id: vehicle.id,
    displayName: vehicle.displayName,
    plate: vehicle.plate,
    modelYear: vehicle.modelYear,
    currentOdometer: vehicle.currentOdometer,
    fuelTypeLabel: fuelTypeLabel(vehicle.fuelType),
    activityLabel: activityLabel(vehicle.currentActivity?.activityType),
    color: vehicle.color,
    statusLabel: vehicle.status === "active" ? "Activo" : vehicle.status,
    statusTone: vehicle.status === "active" ? "success" : "muted",
    verified: vehicle.verificationStatus === "verified",
    photoUrl: vehicle.photoUrl ?? null,
  };
}

function formatEventDate(isoDate: string): string {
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

function isFuelExpense(expense: IVehicleExpenseApiItem): boolean {
  const code = expense.categoryCode.toLowerCase();
  return code.includes("fuel") || code.includes("combustible");
}

function isMaintenanceExpense(expense: IVehicleExpenseApiItem): boolean {
  return Boolean(expense.maintenance);
}

function mapExpenseToEvent(expense: IVehicleExpenseApiItem): IVehicleDetailEvent {
  const fuel = isFuelExpense(expense);
  const workshop = isMaintenanceExpense(expense);
  const style = resolveExpenseCategoryStyle(
    expense.categoryCode,
    workshop,
  );
  const filter: Exclude<VehicleDetailEventFilter, "all"> = fuel
    ? "fuel"
    : workshop
      ? "workshop"
      : "other";

  return {
    id: expense.id,
    filter,
    title: expense.description?.trim() || expense.categoryName,
    subtitle: [
      expense.providerName,
      `${new Intl.NumberFormat("es-CO").format(expense.odometer)} km`,
    ]
      .filter(Boolean)
      .join(" · "),
    categoryLabel: expense.categoryName,
    categoryTone: style.categoryTone,
    amount: -Math.abs(expense.amount),
    currency: expense.currency,
    dateLabel: formatEventDate(expense.date),
    icon: style.icon,
    attachmentId: expense.attachmentId,
  };
}

function mapIncomeToEvent(income: IVehicleIncomeApiItem): IVehicleDetailEvent {
  const periodLabel =
    INCOME_PERIOD_OPTIONS.find((option) => option.value === income.period)
      ?.label ?? income.period;
  const odometerLabel =
    income.odometer === null
      ? null
      : `${new Intl.NumberFormat("es-CO").format(income.odometer)} km`;

  return {
    id: income.id,
    filter: "income",
    title: income.description?.trim() || "Ingreso",
    subtitle: [periodLabel, odometerLabel].filter(Boolean).join(" · "),
    categoryLabel: "Ingreso",
    categoryTone: "success",
    amount: Math.abs(income.amount),
    currency: income.currency,
    dateLabel: formatEventDate(income.date),
    icon: Banknote,
    attachmentId: null,
  };
}

function resolveNextService(
  reminders: readonly IVehicleReminderApiItem[],
  currentOdometer: number,
): { progress: IServiceProgress | null; dueDateLabel: string | null } {
  const pending = reminders.filter((item) => item.status === "pending");
  const byOdometer = pending
    .filter((item) => item.dueOdometer != null)
    .sort(
      (a, b) => (a.dueOdometer ?? 0) - (b.dueOdometer ?? 0),
    )
    .find((item) => (item.dueOdometer ?? 0) >= currentOdometer)
    ?? pending
      .filter((item) => item.dueOdometer != null)
      .sort((a, b) => (a.dueOdometer ?? 0) - (b.dueOdometer ?? 0))[0];

  const typeLabel = (type: string) =>
    REMINDER_TYPE_OPTIONS.find((option) => option.value === type)?.label ?? type;

  if (byOdometer?.dueOdometer != null) {
    const target = byOdometer.dueOdometer;
    const remainingKm = Math.max(0, target - currentOdometer);
    const windowKm = Math.max(target, 1);
    const done = Math.min(currentOdometer, target);
    return {
      progress: {
        label: typeLabel(byOdometer.type),
        remainingKm,
        progressPercent: Math.round((done / windowKm) * 100),
      },
      dueDateLabel: null,
    };
  }

  const byDate = pending
    .filter((item) => item.dueDate)
    .sort((a, b) => (a.dueDate ?? "").localeCompare(b.dueDate ?? ""))[0];

  if (byDate?.dueDate) {
    return {
      progress: null,
      dueDateLabel: `${typeLabel(byDate.type)} · vence el ${formatEventDate(byDate.dueDate)}`,
    };
  }

  return { progress: null, dueDateLabel: null };
}

/**
 * Smart vehicle detail: live API for summary, tabs, edit/delete, attachment preview.
 */
export function VehicleDetail({ vehicleId }: IVehicleDetailProps): JSX.Element {
  const router = useRouter();
  const queryClient = useQueryClient();
  const query = useVehicleDetail(vehicleId, true);
  const expensesQuery = useVehicleExpenses(vehicleId, true);
  const incomesQuery = useVehicleIncomes(vehicleId, true);
  const fuelLogsQuery = useVehicleFuelLogs(vehicleId, true);
  const remindersQuery = useVehicleReminders(vehicleId, true);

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

  const [status, setStatus] = useState<VehicleDetailStatus>("loading");
  const [activeSection, setActiveSection] =
    useState<VehicleDetailSectionId>("summary");
  const [eventFilter, setEventFilter] =
    useState<VehicleDetailEventFilter>("all");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [editingExpense, setEditingExpense] =
    useState<IVehicleExpenseApiItem | null>(null);
  const [editingIncome, setEditingIncome] =
    useState<IVehicleIncomeApiItem | null>(null);
  const [previewAttachmentId, setPreviewAttachmentId] = useState<string | null>(
    null,
  );
  const [deleteConfirmOpen, setDeleteConfirmOpen] = useState(false);

  const header = useMemo((): IVehicleDetailHeader | null => {
    if (query.data) {
      return mapApiHeader(query.data);
    }
    return null;
  }, [query.data]);

  const expenses = expensesQuery.data ?? [];
  const incomes = incomesQuery.data ?? [];
  const fuelLogs = fuelLogsQuery.data ?? [];

  const tabExpenses = useMemo(
    () =>
      [...expenses]
        .filter((expense) => !isFuelExpense(expense))
        .sort((a, b) => b.date.localeCompare(a.date)),
    [expenses],
  );

  const liveEvents = useMemo(() => {
    const expenseItems = [...expenses].sort((a, b) =>
      b.date.localeCompare(a.date),
    );
    const incomeItems = [...incomes].sort((a, b) =>
      b.date.localeCompare(a.date),
    );
    const merged = [
      ...expenseItems.map((expense) => ({
        date: expense.date,
        event: mapExpenseToEvent(expense),
      })),
      ...incomeItems.map((income) => ({
        date: income.date,
        event: mapIncomeToEvent(income),
      })),
    ];
    return merged
      .sort((a, b) => b.date.localeCompare(a.date))
      .map((item) => item.event);
  }, [expenses, incomes]);

  const filteredEvents = useMemo(() => {
    if (eventFilter === "all") {
      return liveEvents;
    }
    return liveEvents.filter((event) => event.filter === eventFilter);
  }, [eventFilter, liveEvents]);

  const metrics = useMemo((): IVehicleDetailMetrics => {
    const periodSummary = summaryQuery.data;
    const embeddedSummary = query.data?.monthSummary;
    if (periodSummary) {
      return {
        monthExpense: periodSummary.totalExpenses,
        monthExpenseTrendLabel: "Gastos del mes en curso",
        monthIncome: periodSummary.totalIncomes,
        monthIncomeTrendLabel: "Ingresos del mes en curso",
        monthProfit: periodSummary.profit,
        monthProfitTrendLabel: "Ingresos − gastos del mes",
        costPerKm: periodSummary.costPerKm,
        kmDriven: periodSummary.kmDriven,
        consumptionKmPerGallon: periodSummary.fuelConsumptionKmPerGallon,
        currency: periodSummary.currency,
      };
    }
    if (embeddedSummary) {
      return {
        monthExpense: embeddedSummary.totalExpenses,
        monthExpenseTrendLabel: "Gastos del mes en curso",
        monthIncome: embeddedSummary.totalIncomes,
        monthIncomeTrendLabel: "Ingresos del mes en curso",
        monthProfit: embeddedSummary.profit,
        monthProfitTrendLabel: "Ingresos − gastos del mes",
        costPerKm: embeddedSummary.costPerKm,
        kmDriven: 0,
        consumptionKmPerGallon: null,
        currency: embeddedSummary.currency,
      };
    }
    return {
      monthExpense: 0,
      monthExpenseTrendLabel: "Gastos del mes en curso",
      monthIncome: 0,
      monthIncomeTrendLabel: "Ingresos del mes en curso",
      monthProfit: 0,
      monthProfitTrendLabel: "Ingresos − gastos del mes",
      costPerKm: null,
      kmDriven: 0,
      consumptionKmPerGallon: null,
      currency: "COP",
    };
  }, [query.data?.monthSummary, summaryQuery.data]);

  const currentOdometer = query.data?.currentOdometer ?? 0;

  const reminders = useMemo(
    () =>
      (remindersQuery.data ?? [])
        .filter((item) => item.status === "pending")
        .slice(0, 5)
        .map((item) =>
          mapReminderToRow(item, currentOdometer, {
            actionLabel: "Ver",
            actionHref: `/vehicles/${vehicleId}/reminders`,
          }),
        ),
    [currentOdometer, remindersQuery.data, vehicleId],
  );

  const nextService = useMemo(
    () => resolveNextService(remindersQuery.data ?? [], currentOdometer),
    [currentOdometer, remindersQuery.data],
  );

  const sectionCounts = useMemo(
    () => ({
      summary: 0,
      expenses: tabExpenses.length,
      fuel: fuelLogs.length,
      incomes: incomes.length,
    }),
    [fuelLogs.length, incomes.length, tabExpenses.length],
  );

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
  }, [
    autoRetryDone,
    query,
    query.data,
    query.error,
    query.isError,
    query.isFetching,
    query.isLoading,
    query.isSuccess,
  ]);

  const invalidateAll = useCallback(async () => {
    await Promise.all([
      queryClient.invalidateQueries({ queryKey: VEHICLE_DETAIL_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: VEHICLE_EXPENSES_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: VEHICLE_INCOMES_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: VEHICLE_FUEL_LOGS_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: VEHICLE_SUMMARY_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY }),
    ]);
  }, [queryClient]);

  const deleteExpenseMutation = useMutation({
    mutationFn: deleteExpense,
    onSuccess: async () => {
      toast.success("Registro eliminado");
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
      toast.success("Ingreso eliminado");
      await invalidateAll();
    },
    onError: (error) => {
      toast.error(
        error instanceof Error ? error.message : "No se pudo eliminar.",
      );
    },
  });

  const deleteVehicleMutation = useMutation({
    mutationFn: () => deleteVehicle(vehicleId),
    onSuccess: async () => {
      toast.success("Vehículo eliminado");
      await queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY });
      setDeleteConfirmOpen(false);
      router.push(APP_ROUTES.vehicles);
    },
    onError: (error) => {
      toast.error(
        error instanceof Error
          ? error.message
          : "No se pudo eliminar el vehículo.",
      );
    },
  });

  const onRetry = useCallback(() => {
    setAutoRetryDone(false);
    void query.refetch();
    void expensesQuery.refetch();
    void incomesQuery.refetch();
    void fuelLogsQuery.refetch();
    void remindersQuery.refetch();
    void summaryQuery.refetch();
  }, [
    expensesQuery,
    fuelLogsQuery,
    incomesQuery,
    query,
    remindersQuery,
    summaryQuery,
  ]);

  const [action, setAction] = useQueryState(
    VEHICLE_ACTION_QUERY_KEY,
    vehicleActionParser,
  );
  const isAddExpenseOpen = action === VEHICLE_ACTION_ADD_EXPENSE;
  const isAddFuelOpen = action === VEHICLE_ACTION_ADD_FUEL;
  const isAddIncomeOpen = action === VEHICLE_ACTION_ADD_INCOME;

  const closeAction = useCallback(() => {
    void setAction(null);
  }, [setAction]);

  const sectionLoading =
    (activeSection === "expenses" && expensesQuery.isLoading) ||
    (activeSection === "fuel" && fuelLogsQuery.isLoading) ||
    (activeSection === "incomes" && incomesQuery.isLoading);

  const timelineLoading =
    expensesQuery.isLoading || incomesQuery.isLoading;

  return (
    <>
      <VehicleDetailView
        status={status}
        vehicleId={vehicleId}
        header={header}
        metrics={metrics}
        sectionCounts={sectionCounts}
        reminders={reminders}
        nextServiceProgress={nextService.progress}
        nextServiceDueLabel={nextService.dueDateLabel}
        activeSection={activeSection}
        onSectionChange={setActiveSection}
        eventFilter={eventFilter}
        onEventFilterChange={setEventFilter}
        filteredEvents={filteredEvents}
        tabExpenses={tabExpenses}
        fuelLogs={fuelLogs}
        incomes={incomes}
        sectionLoading={sectionLoading}
        expensesLoading={timelineLoading}
        onRetry={onRetry}
        errorMessage={errorMessage}
        onEditExpense={setEditingExpense}
        onDeleteExpense={(expenseId) => {
          if (window.confirm("¿Eliminar este registro?")) {
            deleteExpenseMutation.mutate(expenseId);
          }
        }}
        onEditIncome={setEditingIncome}
        onDeleteIncome={(incomeId) => {
          if (window.confirm("¿Eliminar este ingreso?")) {
            deleteIncomeMutation.mutate(incomeId);
          }
        }}
        onDeleteFuel={(expenseId) => {
          if (window.confirm("¿Eliminar este tanqueo?")) {
            deleteExpenseMutation.mutate(expenseId);
          }
        }}
        onPreviewAttachment={setPreviewAttachmentId}
        deleteConfirmOpen={deleteConfirmOpen}
        onDeleteConfirmOpenChange={setDeleteConfirmOpen}
        onConfirmDeleteVehicle={() => {
          deleteVehicleMutation.mutate();
        }}
        deleteVehiclePending={deleteVehicleMutation.isPending}
      />
      <AttachmentPreviewDialog
        attachmentId={previewAttachmentId}
        onClose={() => setPreviewAttachmentId(null)}
      />
      <Dialog
        open={isAddExpenseOpen}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {isAddExpenseOpen ? (
            <ExpenseForm vehicleId={vehicleId} onClose={closeAction} />
          ) : null}
        </DialogContent>
      </Dialog>
      <Dialog
        open={isAddFuelOpen}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {isAddFuelOpen ? (
            <FuelForm vehicleId={vehicleId} onClose={closeAction} />
          ) : null}
        </DialogContent>
      </Dialog>
      <Dialog
        open={isAddIncomeOpen}
        onOpenChange={(open) => {
          if (!open) {
            closeAction();
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {isAddIncomeOpen ? (
            <IncomeForm vehicleId={vehicleId} onClose={closeAction} />
          ) : null}
        </DialogContent>
      </Dialog>
      <Dialog
        open={Boolean(editingExpense)}
        onOpenChange={(open) => {
          if (!open) {
            setEditingExpense(null);
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {editingExpense ? (
            <ExpenseForm
              vehicleId={vehicleId}
              initialExpense={editingExpense}
              onClose={() => setEditingExpense(null)}
            />
          ) : null}
        </DialogContent>
      </Dialog>
      <Dialog
        open={Boolean(editingIncome)}
        onOpenChange={(open) => {
          if (!open) {
            setEditingIncome(null);
          }
        }}
      >
        <DialogContent className="max-h-[min(90vh,40rem)] overflow-y-auto sm:max-w-lg">
          {editingIncome ? (
            <IncomeForm
              vehicleId={vehicleId}
              initialIncome={editingIncome}
              onClose={() => setEditingIncome(null)}
            />
          ) : null}
        </DialogContent>
      </Dialog>
    </>
  );
}
