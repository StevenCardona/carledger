"use client";

import type { JSX } from "react";
import type { FieldErrors, UseFormRegister } from "react-hook-form";

import {
  REMINDER_TYPE_OPTIONS,
  type ReminderFormValues,
} from "@/features/vehicles/reminders/types/reminder-form-schema";
import { FieldLabel } from "@/shared/components/field-label";
import { Button } from "@/shared/components/ui/button";
import {
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";

export interface IReminderFormViewProps {
  vehicleLabel: string;
  currentOdometerLabel: string;
  register: UseFormRegister<ReminderFormValues>;
  errors: FieldErrors<ReminderFormValues>;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

const fieldClassName =
  "h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60";

/**
 * Quick reminder create markup for the reminders dialog.
 */
export function ReminderFormView({
  vehicleLabel,
  currentOdometerLabel,
  register,
  errors,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IReminderFormViewProps): JSX.Element {
  return (
    <div className="space-y-4">
      <DialogHeader>
        <DialogTitle>Nuevo recordatorio</DialogTitle>
        <DialogDescription>
          Para {vehicleLabel}. Indica fecha y/o km (odómetro actual:{" "}
          {currentOdometerLabel}).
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
          <FieldLabel htmlFor="reminder-type" required>
            Tipo
          </FieldLabel>
          <select
            id="reminder-type"
            className={fieldClassName}
            disabled={isSubmitting}
            {...register("type")}
          >
            {REMINDER_TYPE_OPTIONS.map((option) => (
              <option key={option.value} value={option.value}>
                {option.label}
              </option>
            ))}
          </select>
          {errors.type ? (
            <p className="text-xs text-destructive">{errors.type.message}</p>
          ) : null}
        </div>

        <div className="grid gap-3 sm:grid-cols-2">
          <div className="space-y-1.5">
            <FieldLabel htmlFor="reminder-due-date">Fecha</FieldLabel>
            <input
              id="reminder-due-date"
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
          <div className="space-y-1.5">
            <FieldLabel htmlFor="reminder-due-odometer">Odómetro (km)</FieldLabel>
            <input
              id="reminder-due-odometer"
              type="number"
              inputMode="numeric"
              min={0}
              step={1}
              className={fieldClassName}
              disabled={isSubmitting}
              {...register("dueOdometer")}
            />
            {errors.dueOdometer ? (
              <p className="text-xs text-destructive">
                {errors.dueOdometer.message}
              </p>
            ) : null}
          </div>
        </div>

        <div className="space-y-1.5">
          <FieldLabel htmlFor="reminder-notes">Notas</FieldLabel>
          <textarea
            id="reminder-notes"
            rows={2}
            className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60"
            disabled={isSubmitting}
            {...register("notes")}
          />
          {errors.notes ? (
            <p className="text-xs text-destructive">{errors.notes.message}</p>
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
            {isSubmitting ? "Guardando…" : "Crear recordatorio"}
          </Button>
        </DialogFooter>
      </form>
    </div>
  );
}
