"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";

import {
  INCOME_DESCRIPTION_SUGGESTIONS,
  INCOME_REPEAT_FREQUENCY_OPTIONS,
  type IncomeFormValues,
} from "@/features/vehicles/capture/income/types/income-form-schema";
import { CaptureFormShell } from "@/shared/components/capture-form-shell";
import { FieldLabel } from "@/shared/components/field-label";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import { DialogFooter } from "@/shared/components/ui/dialog";
import { Switch } from "@/shared/components/ui/switch";
import { cn } from "@/lib/utils";

export interface IIncomeFormViewProps {
  vehicleLabel: string;
  mode?: "create" | "edit";
  register: UseFormRegister<IncomeFormValues>;
  watch: UseFormWatch<IncomeFormValues>;
  setValue: UseFormSetValue<IncomeFormValues>;
  errors: FieldErrors<IncomeFormValues>;
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

/**
 * Income capture: amount + optional description; optional repeating schedule (B-07).
 */
export function IncomeFormView({
  vehicleLabel,
  mode = "create",
  register,
  watch,
  setValue,
  errors,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IIncomeFormViewProps): JSX.Element {
  const description = watch("description") ?? "";
  const repeats = watch("repeats");
  const frequency = watch("frequency");
  const isEdit = mode === "edit";

  return (
    <CaptureFormShell
      title={isEdit ? "Editar ingreso" : "Registrar ingreso"}
      description={
        isEdit
          ? `Actualiza el ingreso de ${vehicleLabel}.`
          : `Captura rápida para ${vehicleLabel}.`
      }
      catalogStatus={catalogStatus}
      catalogErrorMessage={catalogErrorMessage}
      onRetryCatalog={onRetryCatalog}
    >
      <form
        className="space-y-4"
        onSubmit={(event) => {
          event.preventDefault();
          onSubmit();
        }}
        noValidate
      >
        <div className="space-y-1.5">
          <FieldLabel htmlFor="income-amount" required>
            ¿Cuánto te entró?
          </FieldLabel>
          <input
            id="income-amount"
            type="number"
            inputMode="decimal"
            min={1}
            step="1"
            placeholder="150000"
            className={formFieldClassName}
            disabled={isSubmitting}
            {...register("amount")}
          />
          {errors.amount ? (
            <p className="text-sm text-destructive">{errors.amount.message}</p>
          ) : null}
        </div>

        <div className="space-y-1.5">
          <FieldLabel htmlFor="income-description">¿De qué fue?</FieldLabel>
          <div className="mb-2 flex flex-wrap gap-2">
            {INCOME_DESCRIPTION_SUGGESTIONS.map((suggestion) => {
              const selected = description === suggestion;
              return (
                <button
                  key={suggestion}
                  type="button"
                  disabled={isSubmitting}
                  className={cn(
                    "min-h-11 rounded-xl px-3 py-2 text-sm font-medium ring-1 transition-colors",
                    selected
                      ? "bg-primary text-primary-foreground ring-primary"
                      : "bg-background text-foreground ring-border hover:bg-muted",
                  )}
                  onClick={() => {
                    setValue("description", suggestion, {
                      shouldDirty: true,
                      shouldValidate: true,
                    });
                  }}
                >
                  {suggestion}
                </button>
              );
            })}
          </div>
          <input
            id="income-description"
            type="text"
            maxLength={200}
            placeholder="Ingreso"
            className={formFieldClassName}
            disabled={isSubmitting}
            {...register("description")}
          />
        </div>

        <div className="space-y-1.5">
          <FieldLabel htmlFor="income-date">Fecha</FieldLabel>
          <input
            id="income-date"
            type="date"
            className={formFieldClassName}
            disabled={isSubmitting}
            {...register("date")}
          />
          {errors.date ? (
            <p className="text-sm text-destructive">{errors.date.message}</p>
          ) : null}
        </div>

        {!isEdit ? (
          <div className="space-y-3 rounded-xl bg-muted/40 px-3 py-3">
            <div className="flex items-center justify-between gap-3">
              <FieldLabel htmlFor="income-repeats" className="mb-0">
                Se repite
              </FieldLabel>
              <Switch
                id="income-repeats"
                checked={repeats}
                disabled={isSubmitting}
                onCheckedChange={(checked) => {
                  setValue("repeats", checked, {
                    shouldDirty: true,
                    shouldValidate: true,
                  });
                }}
              />
            </div>

            {repeats ? (
              <div className="space-y-3 border-t border-border/50 pt-3">
                <div className="space-y-2">
                  <p className="text-sm font-medium">Frecuencia</p>
                  <div className="space-y-1">
                    {INCOME_REPEAT_FREQUENCY_OPTIONS.map((option) => (
                      <label
                        key={option.id}
                        className="flex min-h-11 cursor-pointer items-center gap-2 rounded-lg px-1 hover:bg-muted/60"
                      >
                        <input
                          type="radio"
                          name="income-frequency"
                          checked={frequency === option.id}
                          disabled={isSubmitting}
                          onChange={() => {
                            setValue("frequency", option.id, {
                              shouldDirty: true,
                              shouldValidate: true,
                            });
                          }}
                        />
                        <span className="text-sm">{option.label}</span>
                      </label>
                    ))}
                  </div>
                </div>

                <div className="space-y-1.5">
                  <FieldLabel htmlFor="income-ends-on">Hasta</FieldLabel>
                  <input
                    id="income-ends-on"
                    type="date"
                    className={formFieldClassName}
                    disabled={isSubmitting}
                    {...register("endsOn")}
                  />
                  {errors.endsOn ? (
                    <p className="text-sm text-destructive">
                      {errors.endsOn.message}
                    </p>
                  ) : (
                    <p className="text-xs text-muted-foreground">
                      Opcional. Sin fecha, se genera hasta que lo detengas.
                    </p>
                  )}
                </div>
              </div>
            ) : null}
          </div>
        ) : null}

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
            {isSubmitting
              ? "Guardando…"
              : isEdit
                ? "Guardar cambios"
                : repeats
                  ? "Guardar ingreso repetido"
                  : "Guardar ingreso"}
          </Button>
        </DialogFooter>
      </form>
    </CaptureFormShell>
  );
}
