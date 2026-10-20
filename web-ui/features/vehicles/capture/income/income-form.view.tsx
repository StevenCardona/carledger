"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormSetValue,
  UseFormWatch,
} from "react-hook-form";

import {
  INCOME_PERIOD_OPTIONS,
  type IncomeFormValues,
} from "@/features/vehicles/capture/income/types/income-form-schema";
import type { IVehicleActivityApiItem } from "@/features/vehicles/capture/income/types/vehicle-activity";
import { ACTIVITY_TYPE_OPTIONS } from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import { CaptureFormShell } from "@/shared/components/capture-form-shell";
import { FieldLabel } from "@/shared/components/field-label";
import { SearchableSelect } from "@/shared/components/searchable-select";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { Button } from "@/shared/components/ui/button";
import { DialogFooter } from "@/shared/components/ui/dialog";

export interface IIncomeFormViewProps {
  vehicleLabel: string;
  mode?: "create" | "edit";
  register: UseFormRegister<IncomeFormValues>;
  watch: UseFormWatch<IncomeFormValues>;
  setValue: UseFormSetValue<IncomeFormValues>;
  errors: FieldErrors<IncomeFormValues>;
  activities: readonly IVehicleActivityApiItem[];
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancel: () => void;
}

function activityOptionLabel(activity: IVehicleActivityApiItem): string {
  const typeLabel =
    ACTIVITY_TYPE_OPTIONS.find(
      (option) => option.value === activity.activityType,
    )?.label ?? activity.activityType;
  const current = activity.endedOn ? "" : " (vigente)";
  const platform = activity.platformOrClient
    ? ` · ${activity.platformOrClient}`
    : "";
  return `${typeLabel}${platform}${current}`;
}

/**
 * Quick income capture markup for the detail dialog.
 */
export function IncomeFormView({
  vehicleLabel,
  mode = "create",
  register,
  watch,
  setValue,
  errors,
  activities,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  onSubmit,
  onCancel,
}: IIncomeFormViewProps): JSX.Element {
  const period = watch("period");
  const activityId = watch("activityId");
  const isEdit = mode === "edit";

  return (
    <CaptureFormShell
      title={isEdit ? "Editar ingreso" : "Registrar ingreso"}
      description={
        isEdit
          ? `Actualiza el ingreso de ${vehicleLabel}.`
          : `Captura rápida para ${vehicleLabel}. Monto, fecha, periodo y actividad.`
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
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="income-amount" required>
                Monto (COP)
              </FieldLabel>
              <input
                id="income-amount"
                type="number"
                inputMode="decimal"
                min={0}
                step="1"
                className={formFieldClassName}
                aria-invalid={Boolean(errors.amount)}
                {...register("amount")}
              />
              {errors.amount ? (
                <p className="text-xs text-destructive">{errors.amount.message}</p>
              ) : null}
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="income-date" required>
                Fecha
              </FieldLabel>
              <input
                id="income-date"
                type="date"
                className={formFieldClassName}
                aria-invalid={Boolean(errors.date)}
                {...register("date")}
              />
              {errors.date ? (
                <p className="text-xs text-destructive">{errors.date.message}</p>
              ) : null}
            </div>
          </div>

          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="income-period" required>
                Periodo
              </FieldLabel>
              <SearchableSelect
                id="income-period"
                options={INCOME_PERIOD_OPTIONS.map((option) => ({
                  id: option.value,
                  label: option.label,
                }))}
                value={period}
                invalid={Boolean(errors.period)}
                placeholder="Busca un periodo"
                onChange={(next) => {
                  setValue("period", next, {
                    shouldValidate: true,
                  });
                }}
              />
              {errors.period ? (
                <p className="text-xs text-destructive">{errors.period.message}</p>
              ) : null}
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="income-activity" required>
                Actividad
              </FieldLabel>
              <SearchableSelect
                id="income-activity"
                options={activities.map((activity) => ({
                  id: activity.id,
                  label: activityOptionLabel(activity),
                }))}
                value={activityId}
                invalid={Boolean(errors.activityId)}
                placeholder="Busca una actividad"
                disabled={activities.length === 0}
                onChange={(next) => {
                  setValue("activityId", next, {
                    shouldValidate: true,
                  });
                }}
              />
              {errors.activityId ? (
                <p className="text-xs text-destructive">
                  {errors.activityId.message}
                </p>
              ) : null}
              {activities.length === 0 ? (
                <p className="text-xs text-muted-foreground">
                  Este vehículo no tiene actividades. Edítalo para definir una.
                </p>
              ) : null}
            </div>
          </div>

          <div className="space-y-1.5">
            <FieldLabel htmlFor="income-description">Descripción</FieldLabel>
            <input
              id="income-description"
              type="text"
              className={formFieldClassName}
              placeholder="Opcional"
              aria-invalid={Boolean(errors.description)}
              {...register("description")}
            />
            {errors.description ? (
              <p className="text-xs text-destructive">
                {errors.description.message}
              </p>
            ) : null}
          </div>

          {submitError ? (
            <p className="text-sm text-destructive" role="alert">
              {submitError}
            </p>
          ) : null}

          <DialogFooter className="gap-2 sm:gap-0">
            <Button
              type="button"
              variant="outline"
              onClick={onCancel}
              disabled={isSubmitting}
            >
              Cancelar
            </Button>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting
                ? "Guardando…"
                : isEdit
                  ? "Guardar cambios"
                  : "Registrar ingreso"}
            </Button>
          </DialogFooter>
        </form>
    </CaptureFormShell>
  );
}
