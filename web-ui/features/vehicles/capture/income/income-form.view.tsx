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
import { FieldLabel } from "@/shared/components/field-label";
import { Button } from "@/shared/components/ui/button";
import {
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";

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

const fieldClassName =
  "h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:opacity-60";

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
    <div className="space-y-4">
      <DialogHeader>
        <DialogTitle>
          {isEdit ? "Editar ingreso" : "Registrar ingreso"}
        </DialogTitle>
        <DialogDescription>
          {isEdit
            ? `Actualiza el ingreso de ${vehicleLabel}.`
            : `Captura rápida para ${vehicleLabel}. Monto, fecha, periodo y actividad.`}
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
            {catalogErrorMessage ?? "No se pudieron cargar las actividades."}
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
                className={fieldClassName}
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
                className={fieldClassName}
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
              <select
                id="income-period"
                className={fieldClassName}
                aria-invalid={Boolean(errors.period)}
                value={period}
                onChange={(event) => {
                  setValue("period", event.target.value, {
                    shouldValidate: true,
                  });
                }}
              >
                {INCOME_PERIOD_OPTIONS.map((option) => (
                  <option key={option.value} value={option.value}>
                    {option.label}
                  </option>
                ))}
              </select>
              {errors.period ? (
                <p className="text-xs text-destructive">{errors.period.message}</p>
              ) : null}
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="income-activity" required>
                Actividad
              </FieldLabel>
              <select
                id="income-activity"
                className={fieldClassName}
                aria-invalid={Boolean(errors.activityId)}
                value={activityId}
                onChange={(event) => {
                  setValue("activityId", event.target.value, {
                    shouldValidate: true,
                  });
                }}
              >
                <option value="">Selecciona una actividad</option>
                {activities.map((activity) => (
                  <option key={activity.id} value={activity.id}>
                    {activityOptionLabel(activity)}
                  </option>
                ))}
              </select>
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
              className={fieldClassName}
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
      ) : null}
    </div>
  );
}
