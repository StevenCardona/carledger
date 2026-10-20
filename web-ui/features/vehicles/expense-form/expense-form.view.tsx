"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";
import Link from "next/link";

import type { IExpenseCategory } from "@/features/vehicles/types/expense-category";
import type { ExpenseFormValues } from "@/features/vehicles/types/expense-form-schema";
import { PageHeader } from "@/shared/components/page-header";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";

export interface IExpenseFormViewProps {
  vehicleLabel: string;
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
  onSubmit: () => void;
  cancelHref: string;
}

const fieldClassName =
  "h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60";

/**
 * Quick expense capture markup: category, amount, date, odometer.
 */
export function ExpenseFormView({
  vehicleLabel,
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
  onSubmit,
  cancelHref,
}: IExpenseFormViewProps): JSX.Element {
  const categoryId = watch("categoryId");

  return (
    <div className="mx-auto w-full max-w-lg space-y-6">
      <PageHeader
        title="Registrar gasto"
        description={`Captura rápida para ${vehicleLabel}. Monto, categoría, odómetro y fecha.`}
        actions={
          <Button asChild variant="outline">
            <Link href={cancelHref}>Cancelar</Link>
          </Button>
        }
      />

      {catalogStatus === "loading" ? (
        <div className="space-y-4 rounded-xl border border-border bg-card p-4 shadow-sm">
          <Skeleton className="h-4 w-28" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-4 w-20" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-4 w-16" />
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {catalogStatus === "error" ? (
        <div className="space-y-3 rounded-xl border border-border bg-card p-4 shadow-sm">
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
          className="space-y-4 rounded-xl border border-border bg-card p-4 shadow-sm"
          onSubmit={(event) => {
            event.preventDefault();
            onSubmit();
          }}
          noValidate
        >
          <div className="space-y-1.5">
            <label
              htmlFor="expense-category"
              className="text-sm font-medium text-foreground"
            >
              Categoría
            </label>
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
            <label
              htmlFor="expense-amount"
              className="text-sm font-medium text-foreground"
            >
              Monto (COP)
            </label>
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
              <label
                htmlFor="expense-date"
                className="text-sm font-medium text-foreground"
              >
                Fecha
              </label>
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
              <label
                htmlFor="expense-odometer"
                className="text-sm font-medium text-foreground"
              >
                Odómetro (km)
              </label>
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
            <label
              htmlFor="expense-description"
              className="text-sm font-medium text-foreground"
            >
              Descripción{" "}
              <span className="font-normal text-muted-foreground">
                (opcional)
              </span>
            </label>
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

          {submitError ? (
            <p className="text-sm text-destructive" role="alert">
              {submitError}
            </p>
          ) : null}

          <div className="flex flex-col-reverse gap-2 pt-2 sm:flex-row sm:justify-end">
            <Button asChild variant="outline" disabled={isSubmitting}>
              <Link href={cancelHref}>Cancelar</Link>
            </Button>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting ? "Guardando…" : "Guardar gasto"}
            </Button>
          </div>
        </form>
      ) : null}
    </div>
  );
}
