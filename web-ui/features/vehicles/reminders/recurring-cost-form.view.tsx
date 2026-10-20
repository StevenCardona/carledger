"use client";

import type { JSX } from "react";
import type { FieldErrors, UseFormRegister } from "react-hook-form";

import {
  RECURRING_COST_CATEGORY_OPTIONS,
  RECURRING_COST_FREQUENCY_OPTIONS,
  type RecurringCostFormValues,
} from "@/features/vehicles/reminders/types/recurring-cost-form-schema";
import { FieldLabel } from "@/shared/components/field-label";
import { Button } from "@/shared/components/ui/button";
import {
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";

export interface IRecurringCostFormViewProps {
  vehicleLabel: string;
  register: UseFormRegister<RecurringCostFormValues>;
  errors: FieldErrors<RecurringCostFormValues>;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

const fieldClassName =
  "h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60";

/**
 * Quick recurring-cost create markup for the reminders dialog.
 */
export function RecurringCostFormView({
  vehicleLabel,
  register,
  errors,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IRecurringCostFormViewProps): JSX.Element {
  return (
    <div className="space-y-4">
      <DialogHeader>
        <DialogTitle>Nuevo costo recurrente</DialogTitle>
        <DialogDescription>
          Estimación de SOAT, tecnomecánica u otro costo recurrente de{" "}
          {vehicleLabel}.
        </DialogDescription>
      </DialogHeader>

      <form
        className="space-y-3"
        onSubmit={(event) => {
          event.preventDefault();
          onSubmit();
        }}
      >
        <div className="space-y-1.5">
          <FieldLabel htmlFor="cost-category" required>
            Categoría
          </FieldLabel>
          <select
            id="cost-category"
            className={fieldClassName}
            disabled={isSubmitting}
            {...register("category")}
          >
            {RECURRING_COST_CATEGORY_OPTIONS.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
          {errors.category ? (
            <p className="text-xs text-destructive">
              {errors.category.message}
            </p>
          ) : null}
        </div>

        <div className="grid gap-3 sm:grid-cols-2">
          <div className="space-y-1.5">
            <FieldLabel htmlFor="cost-amount" required>
              Monto estimado (COP)
            </FieldLabel>
            <input
              id="cost-amount"
              type="text"
              inputMode="decimal"
              className={fieldClassName}
              disabled={isSubmitting}
              {...register("estimatedAmount")}
            />
            {errors.estimatedAmount ? (
              <p className="text-xs text-destructive">
                {errors.estimatedAmount.message}
              </p>
            ) : null}
          </div>
          <div className="space-y-1.5">
            <FieldLabel htmlFor="cost-due-date" required>
              Vencimiento
            </FieldLabel>
            <input
              id="cost-due-date"
              type="date"
              className={fieldClassName}
              disabled={isSubmitting}
              {...register("dueDate")}
            />
            {errors.dueDate ? (
              <p className="text-xs text-destructive">
                {errors.dueDate.message}
              </p>
            ) : null}
          </div>
        </div>

        <div className="space-y-1.5">
          <FieldLabel htmlFor="cost-frequency" required>
            Frecuencia
          </FieldLabel>
          <select
            id="cost-frequency"
            className={fieldClassName}
            disabled={isSubmitting}
            {...register("frequency")}
          >
            {RECURRING_COST_FREQUENCY_OPTIONS.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
          {errors.frequency ? (
            <p className="text-xs text-destructive">
              {errors.frequency.message}
            </p>
          ) : null}
        </div>

        {submitError ? (
          <p className="text-sm text-destructive" role="alert">
            {submitError}
          </p>
        ) : null}

        <DialogFooter className="gap-2 sm:gap-2">
          <Button
            type="button"
            variant="outline"
            disabled={isSubmitting}
            onClick={onCancel}
          >
            Cancelar
          </Button>
          <Button type="submit" disabled={isSubmitting}>
            {isSubmitting ? "Guardando…" : "Crear costo"}
          </Button>
        </DialogFooter>
      </form>
    </div>
  );
}
