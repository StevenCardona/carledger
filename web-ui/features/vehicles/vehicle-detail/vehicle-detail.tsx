"use client";

import { useCallback, useEffect, useMemo, useState, type JSX } from "react";
import { useSearchParams } from "next/navigation";
import { isAxiosError } from "axios";
import { Banknote, Droplets, FileText, Wrench } from "lucide-react";
import { useQueryState } from "nuqs";

import { vehicleActionParser } from "@/features/vehicles/constants/vehicle-action-parsers";
import {
  VEHICLE_ACTION_ADD_EXPENSE,
  VEHICLE_ACTION_ADD_FUEL,
  VEHICLE_ACTION_ADD_INCOME,
  VEHICLE_ACTION_QUERY_KEY,
} from "@/features/vehicles/constants/vehicle-actions";
import { ExpenseForm } from "@/features/vehicles/expense-form/expense-form";
import { FuelForm } from "@/features/vehicles/fuel-form/fuel-form";
import { IncomeForm } from "@/features/vehicles/income-form/income-form";
import {
  EMPTY_VEHICLE_DETAIL,
  SAMPLE_VEHICLE_DETAIL,
} from "@/features/vehicles/vehicle-detail/constants/sample-vehicle-detail";
import { mapReminderToRow } from "@/features/vehicles/lib/map-reminder-to-row";
import { useVehicleReminders } from "@/features/vehicles/reminders/hooks/use-vehicle-reminders";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { useVehicleExpenses } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-expenses";
import { useVehicleIncomes } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-incomes";
import { INCOME_PERIOD_OPTIONS } from "@/features/vehicles/types/income-form-schema";
import { ACTIVITY_TYPE_OPTIONS } from "@/features/vehicles/types/vehicle-form-schema";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/types/vehicle-expense";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/types/vehicle-income";
import type {
  IVehicleDetailEvent,
  IVehicleDetailHeader,
  IVehicleDetailMetrics,
  IVehicleApiDetail,
  VehicleDetailEventFilter,
  VehicleDetailPreview,
  VehicleDetailSectionId,
} from "@/features/vehicles/types/vehicle-detail";
import {
  VehicleDetailView,
  type VehicleDetailStatus,
} from "@/features/vehicles/vehicle-detail/vehicle-detail.view";
import {
  Dialog,
  DialogContent,
} from "@/shared/components/ui/dialog";

export interface IVehicleDetailProps {
  vehicleId: string;
}

function resolvePreview(raw: string | null): VehicleDetailPreview {
  if (
    raw === "empty" ||
    raw === "error" ||
    raw === "not_found" ||
    raw === "sample"
  ) {
    return raw;
  }
  return "default";
}

function fuelTypeLabel(fuelType: string | null): string {
  if (!fuelType) {
    return "Combustible no indicado";
  }
  const normalized = fuelType.toLowerCase();
  if (normalized === "gasoline" || normalized === "gasolina") {
    return "Gasolina";
  }
  if (normalized === "diesel") {
    return "Diésel";
  }
  if (normalized === "electric") {
    return "Eléctrico";
  }
  if (normalized === "hybrid") {
    return "Híbrido";
  }
  if (normalized === "gas") {
    return "Gas";
  }
  return fuelType;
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

function mapExpenseToEvent(expense: IVehicleExpenseApiItem): IVehicleDetailEvent {
  const code = expense.categoryCode.toLowerCase();
  const isFuel = code.includes("fuel") || code.includes("combustible");
  const isWorkshop =
    Boolean(expense.maintenance) ||
    code.includes("maintenance") ||
    code.includes("manten");
  const filter: Exclude<VehicleDetailEventFilter, "all"> = isFuel
    ? "fuel"
    : isWorkshop
      ? "workshop"
      : "documents";

  const icon = isFuel ? Droplets : isWorkshop ? Wrench : FileText;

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
    categoryTone: isFuel ? "info" : isWorkshop ? "warning" : "muted",
    amount: -Math.abs(expense.amount),
    currency: expense.currency,
    dateLabel: formatEventDate(expense.date),
    icon,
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
  };
}

function sumInDateRange(
  items: readonly { date: string; amount: number }[],
  from: string,
  to: string,
): number {
  return items.reduce((total, item) => {
    if (item.date < from || item.date > to) {
      return total;
    }
    return total + item.amount;
  }, 0);
}

/**
 * Smart vehicle detail: GET /vehicles/{id}, expenses/incomes timeline, live reminders.
 */
export function VehicleDetail({ vehicleId }: IVehicleDetailProps): JSX.Element {
  const searchParams = useSearchParams();
  const preview = resolvePreview(searchParams.get("preview"));
  const useLiveApi = preview === "default";
  const useSampleOnly =
    preview === "sample" || preview === "empty" || preview === "error";

  const query = useVehicleDetail(vehicleId, useLiveApi);
  const expensesQuery = useVehicleExpenses(vehicleId, useLiveApi);
  const incomesQuery = useVehicleIncomes(vehicleId, useLiveApi);
  const remindersQuery = useVehicleReminders(vehicleId, useLiveApi);

  const [status, setStatus] = useState<VehicleDetailStatus>("loading");
  const [activeSection, setActiveSection] =
    useState<VehicleDetailSectionId>("summary");
  const [eventFilter, setEventFilter] =
    useState<VehicleDetailEventFilter>("all");
  const [autoRetryDone, setAutoRetryDone] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | undefined>();
  const [reloadToken, setReloadToken] = useState(0);

  const sampleBase = useMemo(() => {
    if (preview === "empty") {
      return {
        ...EMPTY_VEHICLE_DETAIL,
        header: { ...EMPTY_VEHICLE_DETAIL.header, id: vehicleId },
      };
    }
    return {
      ...SAMPLE_VEHICLE_DETAIL,
      header: { ...SAMPLE_VEHICLE_DETAIL.header, id: vehicleId },
    };
  }, [preview, vehicleId]);

  const header = useMemo((): IVehicleDetailHeader | null => {
    if (preview === "not_found") {
      return null;
    }
    if (useSampleOnly) {
      return sampleBase.header;
    }
    if (query.data) {
      return mapApiHeader(query.data);
    }
    return null;
  }, [preview, query.data, sampleBase.header, useSampleOnly]);

  const liveEvents = useMemo(() => {
    if (useSampleOnly) {
      return sampleBase.events;
    }
    const expenseItems = [...(expensesQuery.data ?? [])].sort((a, b) =>
      b.date.localeCompare(a.date),
    );
    const incomeItems = [...(incomesQuery.data ?? [])].sort((a, b) =>
      b.date.localeCompare(a.date),
    );
    const merged: {
      date: string;
      event: IVehicleDetailEvent;
    }[] = [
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
  }, [
    expensesQuery.data,
    incomesQuery.data,
    sampleBase.events,
    useSampleOnly,
  ]);

  const filteredEvents = useMemo(() => {
    if (eventFilter === "all") {
      return liveEvents;
    }
    return liveEvents.filter((event) => event.filter === eventFilter);
  }, [eventFilter, liveEvents]);

  const sample = useMemo(() => {
    const summary = query.data?.monthSummary;
    const expenses = expensesQuery.data ?? [];
    const incomes = incomesQuery.data ?? [];
    const currentOdometer =
      query.data?.currentOdometer ?? sampleBase.header.currentOdometer;

    let metrics: IVehicleDetailMetrics = sampleBase.metrics;
    if (useLiveApi && summary) {
      const monthExpenses = sumInDateRange(
        expenses,
        summary.from,
        summary.to,
      );
      const monthIncomes = sumInDateRange(incomes, summary.from, summary.to);
      metrics = {
        monthExpense: monthExpenses,
        monthExpenseTrendLabel: "Gastos del mes en curso",
        monthProfit: monthIncomes - monthExpenses,
        monthProfitTrendLabel: "Ingresos − gastos del mes",
        costPerKm: null,
        consumptionKmPerGallon: null,
        currency: summary.currency,
      };
    }

    const reminders =
      useLiveApi && remindersQuery.data
        ? remindersQuery.data
            .filter((item) => item.status === "pending")
            .slice(0, 5)
            .map((item) =>
              mapReminderToRow(item, currentOdometer, {
                actionLabel: "Ver",
                actionHref: `/vehicles/${vehicleId}/reminders`,
              }),
            )
        : sampleBase.reminders;

    return {
      ...sampleBase,
      metrics,
      reminders,
      sectionCounts: {
        ...sampleBase.sectionCounts,
        expenses: useLiveApi
          ? expenses.length
          : sampleBase.sectionCounts.expenses,
        incomes: useLiveApi
          ? incomes.length
          : sampleBase.sectionCounts.incomes,
      },
      events: liveEvents,
    };
  }, [
    expensesQuery.data,
    incomesQuery.data,
    liveEvents,
    query.data?.currentOdometer,
    query.data?.monthSummary,
    remindersQuery.data,
    sampleBase,
    useLiveApi,
    vehicleId,
  ]);

  useEffect(() => {
    if (preview === "not_found") {
      setStatus("not_found");
      return;
    }

    if (preview === "sample") {
      setStatus("success");
      return;
    }

    if (preview === "empty") {
      setStatus("empty_sections");
      return;
    }

    if (preview === "error") {
      setStatus("loading");
      setErrorMessage(undefined);
      const timer = window.setTimeout(() => {
        if (!autoRetryDone) {
          setStatus("error_retry");
          setErrorMessage("Fallo de red simulado. Reintentando…");
          window.setTimeout(() => {
            setAutoRetryDone(true);
            setStatus("error");
            setErrorMessage(
              "No se pudo cargar el detalle después del reintento automático.",
            );
          }, 900);
          return;
        }
        setStatus("error");
        setErrorMessage(
          "No se pudo cargar el detalle después del reintento automático.",
        );
      }, 450);
      return () => window.clearTimeout(timer);
    }

    if (query.isLoading || query.isFetching) {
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
      setStatus("error");
      setErrorMessage(
        query.error instanceof Error
          ? query.error.message
          : "No se pudo cargar el vehículo.",
      );
      return;
    }

    if (query.isSuccess) {
      setStatus("success");
      setErrorMessage(undefined);
    }
  }, [
    autoRetryDone,
    preview,
    query.error,
    query.isError,
    query.isFetching,
    query.isLoading,
    query.isSuccess,
    reloadToken,
  ]);

  const onRetry = useCallback(() => {
    setAutoRetryDone(false);
    setReloadToken((token) => token + 1);
    if (useLiveApi) {
      void query.refetch();
      void expensesQuery.refetch();
      void incomesQuery.refetch();
    }
  }, [expensesQuery, incomesQuery, query, useLiveApi]);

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

  const timelineLoading =
    useLiveApi && (expensesQuery.isLoading || incomesQuery.isLoading);

  return (
    <>
      <VehicleDetailView
        status={status}
        vehicleId={vehicleId}
        header={header}
        sample={sample}
        activeSection={activeSection}
        onSectionChange={setActiveSection}
        eventFilter={eventFilter}
        onEventFilterChange={setEventFilter}
        filteredEvents={filteredEvents}
        expensesLoading={timelineLoading}
        onRetry={onRetry}
        errorMessage={errorMessage}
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
    </>
  );
}
