"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";

import {
  isDocumentConcept,
  PENDING_CONCEPT_OPTIONS,
  type PendingFormValues,
} from "@/features/pendientes/types/pending-form-schema";
import type { IVehicleListItem } from "@/features/vehicles/shared/types/vehicle-list-item";
import { FieldLabel } from "@/shared/components/field-label";
import { SearchableSelect } from "@/shared/components/searchable-select";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import { DialogFooter } from "@/shared/components/ui/dialog";
import { cn } from "@/lib/utils";

export interface IPendingFormViewProps {
  register: UseFormRegister<PendingFormValues>;
  watch: UseFormWatch<PendingFormValues>;
  setValue: UseFormSetValue<PendingFormValues>;
  errors: FieldErrors<PendingFormValues>;
  vehicles: readonly IVehicleListItem[];
  hideVehicleSelect?: boolean;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

/**
 * Agregar pendiente form markup (UX-05).
 */
export function PendingFormView({
  register,
  watch,
  setValue,
  errors,
  vehicles,
  hideVehicleSelect = false,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IPendingFormViewProps): JSX.Element {
  const conceptCode = watch("conceptCode");
  const vehicleId = watch("vehicleId");
  const isDoc = isDocumentConcept(conceptCode);

  return (
    <form
      className="space-y-4"
      onSubmit={(event) => {
        event.preventDefault();
        onSubmit();
      }}
      noValidate
    >
      {!hideVehicleSelect ? (
        <div className="space-y-1.5">
          <FieldLabel htmlFor="pending-vehicle" required>
            Vehículo
          </FieldLabel>
          <SearchableSelect
            id="pending-vehicle"
            options={vehicles.map((vehicle) => ({
              id: vehicle.id,
              label: `${vehicle.displayName} · ${vehicle.plate}`,
            }))}
            value={vehicleId}
            disabled={isSubmitting}
            invalid={Boolean(errors.vehicleId)}
            placeholder="Selecciona un vehículo"
            onChange={(next) => {
              setValue("vehicleId", next, {
                shouldValidate: true,
                shouldDirty: true,
              });
            }}
          />
          {errors.vehicleId ? (
            <p className="text-sm text-destructive">
              {errors.vehicleId.message}
            </p>
          ) : null}
        </div>
      ) : null}

      <div className="space-y-1.5">
        <FieldLabel required>¿Qué es?</FieldLabel>
        <div className="flex flex-wrap gap-2">
          {PENDING_CONCEPT_OPTIONS.map((option) => {
            const selected = conceptCode === option.code;
            return (
              <button
                key={option.code}
                type="button"
                disabled={isSubmitting}
                className={cn(
                  "min-h-11 rounded-xl px-3 py-2 text-sm font-medium ring-1 transition-colors",
                  selected
                    ? "bg-primary text-primary-foreground ring-primary"
                    : "bg-background text-foreground ring-border hover:bg-muted",
                )}
                onClick={() => {
                  setValue("conceptCode", option.code, {
                    shouldValidate: true,
                    shouldDirty: true,
                  });
                  if (isDocumentConcept(option.code)) {
                    setValue("repeatEveryMonths", "12", {
                      shouldDirty: true,
                    });
                  }
                }}
              >
                {option.label}
              </button>
            );
          })}
        </div>
        {errors.conceptCode ? (
          <p className="text-sm text-destructive">
            {errors.conceptCode.message}
          </p>
        ) : null}
      </div>

      {conceptCode === "other" ? (
        <div className="space-y-1.5">
          <FieldLabel htmlFor="pending-title" required>
            ¿Cómo se llama?
          </FieldLabel>
          <input
            id="pending-title"
            type="text"
            maxLength={80}
            className={formFieldClassName}
            disabled={isSubmitting}
            {...register("title")}
          />
          {errors.title ? (
            <p className="text-sm text-destructive">{errors.title.message}</p>
          ) : null}
        </div>
      ) : null}

      <div className="space-y-1.5">
        <FieldLabel required>¿Cuándo?</FieldLabel>
        {isDoc || !conceptCode ? (
          <div className="space-y-1.5">
            <FieldLabel htmlFor="pending-due-date">
              Fecha de vencimiento
            </FieldLabel>
            <input
              id="pending-due-date"
              type="date"
              className={formFieldClassName}
              disabled={isSubmitting}
              {...register("dueDate")}
            />
            {errors.dueDate ? (
              <p className="text-sm text-destructive">
                {errors.dueDate.message}
              </p>
            ) : null}
          </div>
        ) : (
          <div className="grid gap-3 sm:grid-cols-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="pending-due-km">A los ___ km</FieldLabel>
              <input
                id="pending-due-km"
                type="number"
                inputMode="numeric"
                min={0}
                className={formFieldClassName}
                disabled={isSubmitting}
                {...register("dueOdometerKm")}
              />
            </div>
            <div className="space-y-1.5">
              <FieldLabel htmlFor="pending-due-date-alt">En fecha</FieldLabel>
              <input
                id="pending-due-date-alt"
                type="date"
                className={formFieldClassName}
                disabled={isSubmitting}
                {...register("dueDate")}
              />
            </div>
            {errors.dueDate ? (
              <p className="text-sm text-destructive sm:col-span-2">
                {errors.dueDate.message}
              </p>
            ) : null}
          </div>
        )}
      </div>

      <div className="space-y-1.5">
        <FieldLabel htmlFor="pending-amount">Valor aproximado</FieldLabel>
        <input
          id="pending-amount"
          type="number"
          inputMode="decimal"
          min={0}
          className={formFieldClassName}
          disabled={isSubmitting}
          {...register("estimatedAmount")}
        />
      </div>

      {submitError ? (
        <p className="text-sm text-destructive" role="alert">
          {submitError}
        </p>
      ) : null}

      <DialogFooter>
        <Button
          type="button"
          variant="outline"
          disabled={isSubmitting}
          onClick={onCancel}
        >
          Cancelar
        </Button>
        <Button type="submit" disabled={isSubmitting}>
          {isSubmitting ? "Guardando…" : "Guardar pendiente"}
        </Button>
      </DialogFooter>
    </form>
  );
}
