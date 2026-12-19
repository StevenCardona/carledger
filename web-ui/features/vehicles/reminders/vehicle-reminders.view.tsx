"use client";

import type { JSX } from "react";
import Link from "next/link";
import { ArrowLeft, Check, Plus, RefreshCw } from "lucide-react";

import type { IVehicleRecurringCostApiItem } from "@/features/vehicles/reminders/types/vehicle-recurring-cost";
import {
  RECURRING_COST_CATEGORY_OPTIONS,
  RECURRING_COST_FREQUENCY_OPTIONS,
} from "@/features/vehicles/reminders/types/recurring-cost-form-schema";
import type { IReminderRow } from "@/shared/components/reminders-card";
import { RemindersCard } from "@/shared/components/reminders-card";
import { MoneyText } from "@/shared/components/money-text";
import { PageHeader } from "@/shared/components/page-header";
import { formatIsoDateEsCO } from "@/shared/lib/format-es-co";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { vehicleDetailHref } from "@/features/vehicles/shared/constants/vehicle-actions";

export type VehicleRemindersStatus =
  | "loading"
  | "success"
  | "empty"
  | "error"
  | "not_found";

export interface IVehicleRemindersViewProps {
  status: VehicleRemindersStatus;
  vehicleId: string;
  vehicleLabel: string;
  pendingRows: readonly IReminderRow[];
  completedRows: readonly IReminderRow[];
  recurringCosts: readonly IVehicleRecurringCostApiItem[];
  completingId: string | null;
  errorMessage?: string;
  onRetry: () => void;
  onAddReminder: () => void;
  onAddRecurringCost: () => void;
  onComplete: (reminderId: string) => void;
}

function categoryLabel(category: string): string {
  return (
    RECURRING_COST_CATEGORY_OPTIONS.find((option) => option.value === category)
      ?.label ?? category
  );
}

function frequencyLabel(frequency: string): string {
  return (
    RECURRING_COST_FREQUENCY_OPTIONS.find(
      (option) => option.value === frequency,
    )?.label ?? frequency
  );
}

/**
 * Reminders and recurring-costs screen markup.
 */
export function VehicleRemindersView({
  status,
  vehicleId,
  vehicleLabel,
  pendingRows,
  completedRows,
  recurringCosts,
  completingId,
  errorMessage,
  onRetry,
  onAddReminder,
  onAddRecurringCost,
  onComplete,
}: IVehicleRemindersViewProps): JSX.Element {
  const recurringTotal = recurringCosts.reduce(
    (sum, cost) => sum + (Number(cost.estimatedAmount) || 0),
    0,
  );
  const recurringCurrency = recurringCosts[0]?.currency ?? "COP";

  return (
    <div className="mx-auto w-full max-w-5xl space-y-6">
      <div>
        <Link
          href={vehicleDetailHref(vehicleId)}
          className="mb-3 inline-flex items-center gap-1.5 text-sm font-medium text-muted-foreground hover:text-foreground"
        >
          <ArrowLeft className="size-4" aria-hidden />
          Volver al detalle
        </Link>
        <PageHeader
          title="Recordatorios"
          description={`Vencimientos y costos recurrentes de ${vehicleLabel}.`}
          actions={
            <div className="flex flex-wrap gap-2">
              <Button
                type="button"
                className="bg-success text-white hover:bg-success/90"
                onClick={onAddRecurringCost}
              >
                <Plus className="size-4" aria-hidden />
                Costo recurrente
              </Button>
              <Button type="button" onClick={onAddReminder}>
                <Plus className="size-4" aria-hidden />
                Recordatorio
              </Button>
            </div>
          }
        />
      </div>

      {status === "loading" ? (
        <div className="grid gap-6 lg:grid-cols-2">
          <Skeleton className="h-40 rounded-2xl" />
          <Skeleton className="h-40 rounded-2xl" />
        </div>
      ) : null}

      {status === "not_found" ? (
        <p className="rounded-2xl bg-surface-card p-6 text-sm text-muted-foreground shadow-sm ring-1 ring-border/60">
          No encontramos este vehículo.
        </p>
      ) : null}

      {status === "error" ? (
        <div className="rounded-2xl bg-surface-card p-6 shadow-sm ring-1 ring-border/60">
          <p className="text-sm text-destructive">
            {errorMessage ?? "No se pudieron cargar los recordatorios."}
          </p>
          <Button
            type="button"
            variant="outline"
            className="mt-4"
            onClick={onRetry}
          >
            <RefreshCw className="size-4" aria-hidden />
            Reintentar
          </Button>
        </div>
      ) : null}

      {status === "empty" || status === "success" ? (
        <div className="grid gap-6 lg:grid-cols-2 lg:items-start">
          <div className="space-y-6">
            <RemindersCard
              title="Próximos vencimientos"
              items={pendingRows}
              emptyLabel="Sin recordatorios. Crea el primero con el botón de arriba."
              footer={
                pendingRows.length > 0 ? (
                  <ul className="space-y-2">
                    {pendingRows.map((row) => (
                      <li key={`complete-${row.id}`}>
                        <Button
                          type="button"
                          variant="outline"
                          size="sm"
                          className="w-full justify-start"
                          disabled={completingId === row.id}
                          onClick={() => onComplete(row.id)}
                        >
                          <Check className="size-4" aria-hidden />
                          {completingId === row.id
                            ? `Completando ${row.title}…`
                            : `Marcar ${row.title} como completado`}
                        </Button>
                      </li>
                    ))}
                  </ul>
                ) : null
              }
            />

            {completedRows.length > 0 ? (
              <RemindersCard
                title="Completados"
                items={completedRows}
                emptyLabel=""
              />
            ) : null}
          </div>

          <section className="rounded-2xl bg-surface-card p-4 shadow-sm ring-1 ring-border/60 sm:p-5">
            <h2 className="text-base font-semibold text-foreground">
              Costos recurrentes
            </h2>
            {recurringCosts.length === 0 ? (
              <p className="mt-4 text-sm text-muted-foreground">
                Aún no hay costos recurrentes registrados.
              </p>
            ) : (
              <>
                <ul className="mt-4 space-y-3">
                  {recurringCosts.map((cost) => (
                    <li
                      key={cost.id}
                      className="flex flex-wrap items-center justify-between gap-2 border-b border-border/60 pb-3 last:border-0 last:pb-0"
                    >
                      <div className="min-w-0">
                        <p className="text-sm font-medium text-foreground">
                          {categoryLabel(cost.category)}
                        </p>
                        <p className="text-xs text-muted-foreground">
                          Vence el {formatIsoDateEsCO(cost.dueDate)} ·{" "}
                          {frequencyLabel(cost.frequency)}
                        </p>
                      </div>
                      <MoneyText
                        amount={cost.estimatedAmount}
                        currency={cost.currency}
                        className="text-sm font-semibold"
                      />
                    </li>
                  ))}
                </ul>
                <div className="mt-4 flex items-center justify-between border-t border-border pt-4">
                  <span className="text-sm font-medium text-foreground">
                    Total
                  </span>
                  <MoneyText
                    amount={recurringTotal}
                    currency={recurringCurrency}
                    className="text-base font-semibold"
                  />
                </div>
              </>
            )}
          </section>
        </div>
      ) : null}
    </div>
  );
}
