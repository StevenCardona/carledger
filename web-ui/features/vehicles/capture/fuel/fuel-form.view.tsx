"use client";

import { useState, type JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";
import { ChevronDown } from "lucide-react";

import {
  FUEL_LOG_TYPE_OPTIONS,
  type FuelFormValues,
} from "@/features/vehicles/capture/fuel/types/fuel-form-schema";
import { CaptureFormShell } from "@/shared/components/capture-form-shell";
import { FieldLabel } from "@/shared/components/field-label";
import { ProviderAutocomplete } from "@/shared/components/provider-autocomplete";
import { SoftWarning } from "@/shared/components/soft-warning";
import { formatCop } from "@/shared/lib/format-cop";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import { DialogFooter } from "@/shared/components/ui/dialog";
import { Switch } from "@/shared/components/ui/switch";
import { cn } from "@/lib/utils";

export interface IFuelFormViewProps {
  vehicleLabel: string;
  mode?: "create" | "edit";
  register: UseFormRegister<FuelFormValues>;
  watch: UseFormWatch<FuelFormValues>;
  setValue: UseFormSetValue<FuelFormValues>;
  errors: FieldErrors<FuelFormValues>;
  pricePerGallon: number | null;
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  softWarning: string | null;
  onDismissSoftWarning: () => void;
  onSaveAnyway: () => void;
  stationCityId?: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

/**
 * Fuel fill-up markup: amount + gallons; price/gal readonly (UX-07).
 */
export function FuelFormView({
  vehicleLabel,
  mode = "create",
  register,
  watch,
  setValue,
  errors,
  pricePerGallon,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  softWarning,
  onDismissSoftWarning,
  onSaveAnyway,
  stationCityId = null,
  onSubmit,
  onCancel,
}: IFuelFormViewProps): JSX.Element {
  const [detailsOpen, setDetailsOpen] = useState(false);
  const isFullTank = watch("isFullTank");
  const isEdit = mode === "edit";

  return (
    <CaptureFormShell
      title={isEdit ? "Editar tanqueo" : "Registrar tanqueo"}
      description={`Captura rápida para ${vehicleLabel}.`}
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
          <FieldLabel htmlFor="fuel-amount" required>
            ¿Cuánto pagaste?
          </FieldLabel>
          <input
            id="fuel-amount"
            type="number"
            inputMode="decimal"
            min={1}
            step="1"
            placeholder="120000"
            className={formFieldClassName}
            disabled={isSubmitting}
            {...register("amount")}
          />
          {errors.amount ? (
            <p className="text-sm text-destructive">{errors.amount.message}</p>
          ) : null}
        </div>

        <div className="space-y-1.5">
          <FieldLabel htmlFor="fuel-gallons" required>
            ¿Cuántos galones?
          </FieldLabel>
          <input
            id="fuel-gallons"
            type="number"
            inputMode="decimal"
            min={0.1}
            step="0.01"
            placeholder="8.5"
            className={formFieldClassName}
            disabled={isSubmitting}
            {...register("gallons")}
          />
          {errors.gallons ? (
            <p className="text-sm text-destructive">{errors.gallons.message}</p>
          ) : null}
          <p className="text-sm text-muted-foreground" aria-live="polite">
            Precio por galón:{" "}
            <span className="font-medium text-foreground">
              {pricePerGallon != null ? formatCop(pricePerGallon) : "—"}
            </span>
          </p>
        </div>

        <div className="space-y-1.5">
          <FieldLabel htmlFor="fuel-odometer" required>
            Kilometraje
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
            <p className="text-sm text-destructive">{errors.odometer.message}</p>
          ) : null}
        </div>

        <div className="flex items-center justify-between gap-3 rounded-xl bg-muted/40 px-3 py-3">
          <FieldLabel htmlFor="fuel-full" className="mb-0">
            ¿Llenaste el tanque?
          </FieldLabel>
          <Switch
            id="fuel-full"
            checked={isFullTank}
            disabled={isSubmitting}
            onCheckedChange={(checked) => {
              setValue("isFullTank", checked, {
                shouldDirty: true,
                shouldValidate: true,
              });
            }}
          />
        </div>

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
              <div className="space-y-1.5">
                <FieldLabel htmlFor="fuel-date">Fecha</FieldLabel>
                <input
                  id="fuel-date"
                  type="date"
                  className={formFieldClassName}
                  disabled={isSubmitting}
                  {...register("date")}
                />
                {errors.date ? (
                  <p className="text-sm text-destructive">
                    {errors.date.message}
                  </p>
                ) : null}
              </div>
              <div className="space-y-1.5">
                <FieldLabel htmlFor="fuel-station">Estación</FieldLabel>
                <ProviderAutocomplete
                  id="fuel-station"
                  type="fuel_station"
                  value={watch("stationName") ?? ""}
                  cityId={stationCityId}
                  disabled={isSubmitting}
                  placeholder="Busca o escribe la estación"
                  onChange={(name, providerId) => {
                    setValue("stationName", name, {
                      shouldDirty: true,
                      shouldValidate: true,
                    });
                    setValue("stationProviderId", providerId ?? "", {
                      shouldDirty: true,
                    });
                  }}
                />
              </div>
              <div className="space-y-1.5">
                <FieldLabel htmlFor="fuel-type">Tipo de combustible</FieldLabel>
                <select
                  id="fuel-type"
                  className={formFieldClassName}
                  disabled={isSubmitting}
                  {...register("fuelType")}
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
                : "Guardar"}
          </Button>
        </DialogFooter>
      </form>
    </CaptureFormShell>
  );
}
