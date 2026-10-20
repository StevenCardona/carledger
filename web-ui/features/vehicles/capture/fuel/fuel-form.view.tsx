"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";

import {
  FUEL_LOG_TYPE_OPTIONS,
  type FuelFormValues,
} from "@/features/vehicles/capture/fuel/types/fuel-form-schema";
import { CaptureFormShell } from "@/shared/components/capture-form-shell";
import { FieldLabel } from "@/shared/components/field-label";
import { formatMoneyAmount } from "@/shared/components/money-text";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import { DialogFooter } from "@/shared/components/ui/dialog";
import { Switch } from "@/shared/components/ui/switch";

export interface IFuelFormViewProps {
  vehicleLabel: string;
  register: UseFormRegister<FuelFormValues>;
  watch: UseFormWatch<FuelFormValues>;
  setValue: UseFormSetValue<FuelFormValues>;
  errors: FieldErrors<FuelFormValues>;
  totalPreview: number | null;
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

/**
 * Quick fuel fill-up markup for the detail dialog.
 */
export function FuelFormView({
  vehicleLabel,
  register,
  watch,
  setValue,
  errors,
  totalPreview,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IFuelFormViewProps): JSX.Element {
  const fuelType = watch("fuelType");
  const isFullTank = watch("isFullTank");

  return (
    <CaptureFormShell
      title="Registrar tanqueo"
      description={`Captura rápida para ${vehicleLabel}. Galones, precio, odómetro y tipo.`}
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
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="fuel-gallons" required>
                Galones
              </FieldLabel>
              <input
                id="fuel-gallons"
                type="number"
                inputMode="decimal"
                min={0}
                step="0.01"
                placeholder="8.5"
                className={formFieldClassName}
                disabled={isSubmitting}
                {...register("gallons")}
              />
              {errors.gallons ? (
                <p className="text-sm text-destructive">
                  {errors.gallons.message}
                </p>
              ) : null}
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="fuel-price" required>
                Precio por galón (COP)
              </FieldLabel>
              <input
                id="fuel-price"
                type="number"
                inputMode="decimal"
                min={0}
                step="1"
                placeholder="14500"
                className={formFieldClassName}
                disabled={isSubmitting}
                {...register("pricePerGallon")}
              />
              {errors.pricePerGallon ? (
                <p className="text-sm text-destructive">
                  {errors.pricePerGallon.message}
                </p>
              ) : null}
            </div>
          </div>

          <div
            className="rounded-lg bg-muted/50 px-3 py-2 text-sm"
            aria-live="polite"
          >
            <span className="text-muted-foreground">Total estimado: </span>
            <span className="font-semibold text-foreground">
              {totalPreview !== null
                ? formatMoneyAmount(totalPreview, "COP")
                : "—"}
            </span>
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="fuel-date" required>
                Fecha
              </FieldLabel>
              <input
                id="fuel-date"
                type="date"
                className={formFieldClassName}
                disabled={isSubmitting}
                {...register("date")}
              />
              {errors.date ? (
                <p className="text-sm text-destructive">{errors.date.message}</p>
              ) : null}
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="fuel-odometer" required>
                Odómetro (km)
              </FieldLabel>
              <input
                id="fuel-odometer"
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
          </div>

          <div className="space-y-1.5">
            <FieldLabel htmlFor="fuel-type" required>
              Tipo de combustible
            </FieldLabel>
            <select
              id="fuel-type"
              className={formFieldClassName}
              disabled={isSubmitting}
              value={fuelType}
              onChange={(event) => {
                setValue(
                  "fuelType",
                  event.target.value as FuelFormValues["fuelType"],
                  {
                    shouldValidate: true,
                    shouldDirty: true,
                  },
                );
              }}
            >
              {FUEL_LOG_TYPE_OPTIONS.map((option) => (
                <option key={option.value} value={option.value}>
                  {option.label}
                </option>
              ))}
            </select>
            {errors.fuelType ? (
              <p className="text-sm text-destructive">
                {errors.fuelType.message}
              </p>
            ) : null}
          </div>

          <div className="flex items-center justify-between gap-3 rounded-lg border border-border px-3 py-2.5">
            <FieldLabel htmlFor="fuel-full-tank">Tanque lleno</FieldLabel>
            <Switch
              id="fuel-full-tank"
              checked={isFullTank}
              disabled={isSubmitting}
              onCheckedChange={(checked) => {
                setValue("isFullTank", checked, {
                  shouldValidate: true,
                  shouldDirty: true,
                });
              }}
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
              {isSubmitting ? "Guardando…" : "Guardar tanqueo"}
            </Button>
          </DialogFooter>
        </form>
    </CaptureFormShell>
  );
}
