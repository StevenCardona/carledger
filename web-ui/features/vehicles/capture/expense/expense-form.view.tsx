"use client";

import { useState, type JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";
import { ChevronDown } from "lucide-react";

import type { IExpenseConcept } from "@/features/vehicles/shared/types/expense-concept";
import {
  expenseNeedsOdometer,
  type ExpenseFormValues,
} from "@/features/vehicles/capture/expense/types/expense-form-schema";
import { CaptureFormShell } from "@/shared/components/capture-form-shell";
import { FieldLabel } from "@/shared/components/field-label";
import { ProviderAutocomplete } from "@/shared/components/provider-autocomplete";
import { SoftWarning } from "@/shared/components/soft-warning";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import { DialogFooter } from "@/shared/components/ui/dialog";
import { cn } from "@/lib/utils";

export interface IExpenseFormViewProps {
  vehicleLabel: string;
  mode?: "create" | "edit";
  register: UseFormRegister<ExpenseFormValues>;
  watch: UseFormWatch<ExpenseFormValues>;
  setValue: UseFormSetValue<ExpenseFormValues>;
  errors: FieldErrors<ExpenseFormValues>;
  concepts: readonly IExpenseConcept[];
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  softWarning: string | null;
  onDismissSoftWarning: () => void;
  onSaveAnyway: () => void;
  hasExistingAttachment?: boolean;
  providerCityId?: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

/**
 * Expense capture: concept buttons + amount (UX-07).
 */
export function ExpenseFormView({
  vehicleLabel,
  mode = "create",
  register,
  watch,
  setValue,
  errors,
  concepts,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  softWarning,
  onDismissSoftWarning,
  onSaveAnyway,
  hasExistingAttachment = false,
  providerCityId = null,
  onSubmit,
  onCancel,
}: IExpenseFormViewProps): JSX.Element {
  const [detailsOpen, setDetailsOpen] = useState(false);
  const conceptCode = watch("conceptCode");
  const receiptFile = watch("receiptFile") as FileList | undefined;
  const selectedReceiptName = receiptFile?.[0]?.name;
  const isEdit = mode === "edit";
  const needsKm = expenseNeedsOdometer(conceptCode);

  return (
    <CaptureFormShell
      title={isEdit ? "Editar gasto" : "Registrar gasto"}
      description={
        isEdit
          ? `Actualiza el gasto de ${vehicleLabel}.`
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
          <FieldLabel required>¿Qué fue?</FieldLabel>
          <div className="flex flex-wrap gap-2">
            {concepts.map((concept) => {
              const selected = conceptCode === concept.code;
              return (
                <button
                  key={concept.code}
                  type="button"
                  disabled={isSubmitting}
                  onClick={() => {
                    setValue("conceptCode", concept.code, {
                      shouldValidate: true,
                      shouldDirty: true,
                    });
                  }}
                  className={cn(
                    "min-h-11 rounded-xl px-3 py-2 text-sm font-medium ring-1 transition-colors",
                    selected
                      ? "bg-primary text-primary-foreground ring-primary"
                      : "bg-background text-foreground ring-border hover:bg-muted",
                  )}
                >
                  {concept.label}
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

        <div className="space-y-1.5">
          <FieldLabel htmlFor="expense-amount" required>
            ¿Cuánto fue?
          </FieldLabel>
          <input
            id="expense-amount"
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

        <div className="grid gap-4 sm:grid-cols-2">
          <div className="space-y-1.5">
            <FieldLabel htmlFor="expense-date">Fecha</FieldLabel>
            <input
              id="expense-date"
              type="date"
              className={formFieldClassName}
              disabled={isSubmitting}
              {...register("date")}
            />
            {errors.date ? (
              <p className="text-sm text-destructive">{errors.date.message}</p>
            ) : null}
          </div>

          {needsKm ? (
            <div className="space-y-1.5">
              <FieldLabel htmlFor="expense-odometer" required>
                Kilometraje
              </FieldLabel>
              <input
                id="expense-odometer"
                type="number"
                inputMode="numeric"
                min={0}
                step="1"
                className={formFieldClassName}
                disabled={isSubmitting}
                {...register("odometer")}
              />
              {errors.odometer ? (
                <p className="text-sm text-destructive">
                  {errors.odometer.message}
                </p>
              ) : null}
            </div>
          ) : null}
        </div>

        {conceptCode === "other" ? (
          <div className="space-y-1.5">
            <FieldLabel htmlFor="expense-description" required>
              Detalle
            </FieldLabel>
            <input
              id="expense-description"
              type="text"
              maxLength={120}
              placeholder="¿De qué fue?"
              className={formFieldClassName}
              disabled={isSubmitting}
              {...register("description")}
            />
            {errors.description ? (
              <p className="text-sm text-destructive">
                {errors.description.message}
              </p>
            ) : null}
          </div>
        ) : null}

        <div>
          <button
            type="button"
            className="inline-flex min-h-11 items-center gap-1 text-sm font-medium text-primary"
            onClick={() => setDetailsOpen((open) => !open)}
          >
            <ChevronDown
              className={cn(
                "size-4 transition-transform",
                detailsOpen ? "rotate-180" : "",
              )}
              aria-hidden
            />
            Agregar detalles
          </button>
          {detailsOpen ? (
            <div className="mt-3 space-y-3 rounded-xl bg-muted/40 p-3">
              {!needsKm ? (
                <div className="space-y-1.5">
                  <FieldLabel htmlFor="expense-odometer-opt">
                    Kilometraje
                  </FieldLabel>
                  <input
                    id="expense-odometer-opt"
                    type="number"
                    inputMode="numeric"
                    min={0}
                    step="1"
                    className={formFieldClassName}
                    disabled={isSubmitting}
                    {...register("odometer")}
                  />
                </div>
              ) : null}
              {conceptCode !== "other" ? (
                <div className="space-y-1.5">
                  <FieldLabel htmlFor="expense-description-opt">
                    Nota
                  </FieldLabel>
                  <input
                    id="expense-description-opt"
                    type="text"
                    maxLength={120}
                    className={formFieldClassName}
                    disabled={isSubmitting}
                    {...register("description")}
                  />
                </div>
              ) : null}
              <div className="space-y-1.5">
                <FieldLabel htmlFor="expense-provider">
                  Taller o proveedor
                </FieldLabel>
                <ProviderAutocomplete
                  id="expense-provider"
                  type="workshop"
                  value={watch("providerName") ?? ""}
                  cityId={providerCityId}
                  disabled={isSubmitting}
                  placeholder="Busca o escribe un proveedor"
                  onChange={(name) => {
                    setValue("providerName", name, {
                      shouldDirty: true,
                      shouldValidate: true,
                    });
                  }}
                />
              </div>
              <div className="space-y-1.5">
                <FieldLabel htmlFor="expense-receipt">
                  Foto o factura
                </FieldLabel>
                <input
                  id="expense-receipt"
                  type="file"
                  accept="image/jpeg,image/png,image/webp"
                  className="sr-only"
                  disabled={isSubmitting}
                  {...register("receiptFile")}
                />
                <div className="flex flex-wrap items-center gap-3">
                  <Button type="button" variant="outline" asChild>
                    <label
                      htmlFor="expense-receipt"
                      className={
                        isSubmitting
                          ? "pointer-events-none cursor-not-allowed opacity-60"
                          : "cursor-pointer"
                      }
                    >
                      Elegir foto
                    </label>
                  </Button>
                  <span className="text-sm text-muted-foreground">
                    {selectedReceiptName ?? "Ninguna foto seleccionada"}
                  </span>
                </div>
                {hasExistingAttachment ? (
                  <p className="text-xs text-muted-foreground">
                    Ya hay una foto. Si eliges otra, reemplaza la referencia.
                  </p>
                ) : null}
              </div>
            </div>
          ) : null}
        </div>

        {softWarning ? (
          <SoftWarning
            message={softWarning}
            disabled={isSubmitting}
            onSaveAnyway={() => {
              onDismissSoftWarning();
              onSaveAnyway();
            }}
          />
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
          <Button type="submit" disabled={isSubmitting || Boolean(softWarning)}>
            {isSubmitting
              ? "Guardando…"
              : isEdit
                ? "Guardar cambios"
                : "Guardar gasto"}
          </Button>
        </DialogFooter>
      </form>
    </CaptureFormShell>
  );
}
