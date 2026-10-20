"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";

import {
  RECURRING_COST_CATEGORY_OPTIONS,
  RECURRING_COST_FREQUENCY_OPTIONS,
  type RecurringCostFormValues,
} from "@/features/vehicles/reminders/types/recurring-cost-form-schema";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { FieldLabel } from "@/shared/components/field-label";
import { SearchableSelect } from "@/shared/components/searchable-select";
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
  watch: UseFormWatch<RecurringCostFormValues>;
  setValue: UseFormSetValue<RecurringCostFormValues>;
  errors: FieldErrors<RecurringCostFormValues>;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

/**
 * Quick recurring-cost create markup for the reminders dialog.
 */
export function RecurringCostFormView({
  vehicleLabel,
  register,
  watch,
  setValue,
  errors,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IRecurringCostFormViewProps): JSX.Element {
  const category = watch("category");
  const frequency = watch("frequency");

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
          <SearchableSelect
            id="cost-category"
            options={RECURRING_COST_CATEGORY_OPTIONS.map((option) => ({
              id: option.value,
              label: option.label,
            }))}
            value={category}
            disabled={isSubmitting}
            invalid={Boolean(errors.category)}
            placeholder="Busca una categoría"
            onChange={(next) => {
              setValue(
                "category",
                next as RecurringCostFormValues["category"],
                { shouldValidate: true, shouldDirty: true },
              );
            }}
          />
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
              className={formFieldClassName}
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
              className={formFieldClassName}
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
          <SearchableSelect
            id="cost-frequency"
            options={RECURRING_COST_FREQUENCY_OPTIONS.map((option) => ({
              id: option.value,
              label: option.label,
            }))}
            value={frequency}
            disabled={isSubmitting}
            invalid={Boolean(errors.frequency)}
            placeholder="Busca una frecuencia"
            onChange={(next) => {
              setValue(
                "frequency",
                next as RecurringCostFormValues["frequency"],
                { shouldValidate: true, shouldDirty: true },
              );
            }}
          />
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
