"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";

import type { IExpenseCategory } from "@/features/vehicles/capture/expense/types/expense-category";
import type { ExpenseFormValues } from "@/features/vehicles/capture/expense/types/expense-form-schema";
import { FieldLabel } from "@/shared/components/field-label";
import { Button } from "@/shared/components/ui/button";
import {
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";

export interface IExpenseFormViewProps {
  vehicleLabel: string;
  mode?: "create" | "edit";
  register: UseFormRegister<ExpenseFormValues>;
  watch: UseFormWatch<ExpenseFormValues>;
  setValue: UseFormSetValue<ExpenseFormValues>;
  errors: FieldErrors<ExpenseFormValues>;
  categories: readonly IExpenseCategory[];
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  hasExistingAttachment?: boolean;
  onSubmit: () => void;
  onCancel: () => void;
}

const fieldClassName =
  "h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60";

/**
 * Quick expense capture markup for the detail dialog.
 */
export function ExpenseFormView({
  vehicleLabel,
  mode = "create",
  register,
  watch,
  setValue,
  errors,
  categories,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  hasExistingAttachment = false,
  onSubmit,
  onCancel,
}: IExpenseFormViewProps): JSX.Element {
  const categoryId = watch("categoryId");
  const receiptFile = watch("receiptFile") as FileList | undefined;
  const selectedReceiptName = receiptFile?.[0]?.name;
  const isEdit = mode === "edit";

  return (
    <div className="space-y-4">
      <DialogHeader>
        <DialogTitle>{isEdit ? "Editar gasto" : "Registrar gasto"}</DialogTitle>
        <DialogDescription>
          {isEdit
            ? `Actualiza el gasto de ${vehicleLabel}.`
            : `Captura rápida para ${vehicleLabel}. Monto, categoría, odómetro y fecha.`}
          <span className="sr-only">
            {" "}
            Los campos con asterisco son obligatorios.
          </span>
        </DialogDescription>
      </DialogHeader>

      {catalogStatus === "loading" ? (
        <div className="space-y-3">
          <Skeleton className="h-4 w-28" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-4 w-20" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {catalogStatus === "error" ? (
        <div className="space-y-3">
          <p className="text-sm text-destructive">
            {catalogErrorMessage ?? "No se pudieron cargar las categorías."}
          </p>
          <Button type="button" variant="outline" onClick={onRetryCatalog}>
            Reintentar
          </Button>
        </div>
      ) : null}

      {catalogStatus === "success" ? (
        <form
          className="space-y-4"
          onSubmit={(event) => {
            event.preventDefault();
            onSubmit();
          }}
          noValidate
        >
          <div className="space-y-1.5">
            <FieldLabel htmlFor="expense-category" required>
              Categoría
            </FieldLabel>
            <select
              id="expense-category"
              className={fieldClassName}
              disabled={isSubmitting}
              value={categoryId}
              onChange={(event) => {
                setValue("categoryId", event.target.value, {
                  shouldValidate: true,
                  shouldDirty: true,
                });
              }}
            >
              <option value="" disabled>
                Selecciona una categoría
              </option>
              {categories.map((category) => (
                <option key={category.id} value={category.id}>
                  {category.name}
                </option>
              ))}
            </select>
            {errors.categoryId ? (
              <p className="text-sm text-destructive">
                {errors.categoryId.message}
              </p>
            ) : null}
          </div>

          <div className="space-y-1.5">
            <FieldLabel htmlFor="expense-amount" required>
              Monto (COP)
            </FieldLabel>
            <input
              id="expense-amount"
              type="number"
              inputMode="decimal"
              min={0}
              step="1"
              placeholder="150000"
              className={fieldClassName}
              disabled={isSubmitting}
              {...register("amount")}
            />
            {errors.amount ? (
              <p className="text-sm text-destructive">{errors.amount.message}</p>
            ) : null}
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="expense-date" required>
                Fecha
              </FieldLabel>
              <input
                id="expense-date"
                type="date"
                className={fieldClassName}
                disabled={isSubmitting}
                {...register("date")}
              />
              {errors.date ? (
                <p className="text-sm text-destructive">{errors.date.message}</p>
              ) : null}
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="expense-odometer" required>
                Odómetro (km)
              </FieldLabel>
              <input
                id="expense-odometer"
                type="number"
                inputMode="numeric"
                min={0}
                step="1"
                className={fieldClassName}
                disabled={isSubmitting}
                {...register("odometer")}
              />
              {errors.odometer ? (
                <p className="text-sm text-destructive">
                  {errors.odometer.message}
                </p>
              ) : null}
            </div>
          </div>

          <div className="space-y-1.5">
            <FieldLabel htmlFor="expense-description">
              Descripción{" "}
              <span className="font-normal text-muted-foreground">
                (opcional)
              </span>
            </FieldLabel>
            <input
              id="expense-description"
              type="text"
              maxLength={1000}
              placeholder="Ej. cambio de aceite"
              className={fieldClassName}
              disabled={isSubmitting}
              {...register("description")}
            />
            {errors.description ? (
              <p className="text-sm text-destructive">
                {errors.description.message}
              </p>
            ) : null}
          </div>

          <div className="space-y-1.5">
            <FieldLabel htmlFor="expense-receipt">
              Foto{" "}
              <span className="font-normal text-muted-foreground">
                (opcional)
              </span>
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
            <p className="text-xs text-muted-foreground">
              JPG, PNG o WebP. Máximo 2 MB.
            </p>
            {errors.receiptFile ? (
              <p className="text-sm text-destructive">
                {typeof errors.receiptFile.message === "string"
                  ? errors.receiptFile.message
                  : "Solo fotos JPG, PNG o WebP, de hasta 2 MB."}
              </p>
            ) : null}
            {hasExistingAttachment ? (
              <p className="text-xs text-muted-foreground">
                Ya hay una foto. Si eliges otra, reemplaza la referencia.
              </p>
            ) : null}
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
              {isSubmitting
                ? "Guardando…"
                : isEdit
                  ? "Guardar cambios"
                  : "Guardar gasto"}
            </Button>
          </DialogFooter>
        </form>
      ) : null}
    </div>
  );
}
