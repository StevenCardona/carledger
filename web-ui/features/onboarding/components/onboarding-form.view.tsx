"use client";

import type { JSX } from "react";
import type {
  Control,
  FieldErrors,
  UseFormHandleSubmit,
  UseFormRegister,
} from "react-hook-form";
import { Controller } from "react-hook-form";

import type { IOnboardingSelectOption } from "@/features/onboarding/types/catalog-city";
import type { OnboardingFormValues } from "@/features/onboarding/types/onboarding-form-schema";
import { FieldLabel, RequiredMark } from "@/shared/components/field-label";
import { SearchableSelect } from "@/shared/components/searchable-select";
import { Button } from "@/shared/components/ui/button";

interface IOnboardingFormViewProps {
  departments: readonly IOnboardingSelectOption[];
  cities: readonly IOnboardingSelectOption[];
  citiesStatus: "loading" | "success" | "empty" | "error";
  citiesErrorMessage?: string;
  onRetryCities: () => void;
  control: Control<OnboardingFormValues>;
  register: UseFormRegister<OnboardingFormValues>;
  handleSubmit: UseFormHandleSubmit<OnboardingFormValues>;
  errors: FieldErrors<OnboardingFormValues>;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: (values: OnboardingFormValues) => void;
  onDepartmentChange: (departmentId: string) => void;
}

/**
 * Onboarding form markup (department, city, phone, Ley 1581 consent).
 */
export function OnboardingFormView({
  departments,
  cities,
  citiesStatus,
  citiesErrorMessage,
  onRetryCities,
  control,
  register,
  handleSubmit,
  errors,
  isSubmitting,
  submitError,
  onSubmit,
  onDepartmentChange,
}: IOnboardingFormViewProps): JSX.Element {
  const catalogDisabled =
    citiesStatus === "loading" ||
    citiesStatus === "error" ||
    citiesStatus === "empty";

  return (
    <form
      onSubmit={handleSubmit(onSubmit)}
      className="mx-auto w-full max-w-md space-y-6 rounded-2xl border border-border bg-card p-6 shadow-sm"
      noValidate
    >
      <div>
        <h1 className="text-2xl font-bold text-foreground">
          Completa tu perfil
        </h1>
        <p className="mt-2 text-sm text-muted-foreground">
          Necesitamos estos datos para guardar tu información en CarLedger.
          No podrás continuar hasta completarlos.
          <span className="sr-only">
            {" "}
            Los campos con asterisco son obligatorios.
          </span>
        </p>
      </div>

      <div className="space-y-2">
        <FieldLabel htmlFor="departmentId" className="block" required>
          Departamento
        </FieldLabel>
        <Controller
          name="departmentId"
          control={control}
          render={({ field }) => (
            <SearchableSelect
              id="departmentId"
              options={departments}
              value={field.value}
              onChange={(next) => {
                field.onChange(next);
                onDepartmentChange(next);
              }}
              onBlur={field.onBlur}
              placeholder={
                citiesStatus === "loading"
                  ? "Cargando departamentos…"
                  : "Busca tu departamento"
              }
              disabled={catalogDisabled}
              invalid={Boolean(errors.departmentId)}
              emptyMessage="No hay departamentos que coincidan"
            />
          )}
        />
        {citiesStatus === "error" ? (
          <div className="flex flex-col gap-2">
            <p className="text-sm text-destructive" role="alert">
              {citiesErrorMessage ??
                "No se pudieron cargar las ciudades. Intenta de nuevo."}
            </p>
            <Button
              type="button"
              variant="outline"
              size="sm"
              onClick={onRetryCities}
            >
              Recargar ciudades
            </Button>
          </div>
        ) : null}
        {citiesStatus === "empty" ? (
          <p className="text-sm text-destructive" role="alert">
            No hay ciudades disponibles. Contacta soporte o reintenta más tarde.
          </p>
        ) : null}
        {errors.departmentId ? (
          <p className="text-sm text-destructive" role="alert">
            {errors.departmentId.message}
          </p>
        ) : null}
      </div>

      <div className="space-y-2">
        <FieldLabel htmlFor="cityId" className="block" required>
          Ciudad de residencia
        </FieldLabel>
        <Controller
          name="cityId"
          control={control}
          render={({ field }) => (
            <SearchableSelect
              id="cityId"
              options={cities}
              value={field.value}
              onChange={field.onChange}
              onBlur={field.onBlur}
              placeholder={
                catalogDisabled
                  ? "Cargando ciudades…"
                  : field.value === "" && cities.length === 0
                    ? "Primero selecciona un departamento"
                    : "Busca tu ciudad"
              }
              disabled={catalogDisabled || cities.length === 0}
              invalid={Boolean(errors.cityId)}
              emptyMessage="No hay ciudades que coincidan"
            />
          )}
        />
        {errors.cityId ? (
          <p className="text-sm text-destructive" role="alert">
            {errors.cityId.message}
          </p>
        ) : null}
      </div>

      <div className="space-y-2">
        <FieldLabel htmlFor="phone" className="block">
          Teléfono{" "}
          <span className="font-normal text-muted-foreground">(opcional)</span>
        </FieldLabel>
        <input
          id="phone"
          type="tel"
          autoComplete="tel"
          placeholder="Ej. 300 123 4567"
          className="h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none placeholder:text-muted-foreground focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
          aria-invalid={Boolean(errors.phone)}
          {...register("phone")}
        />
        {errors.phone ? (
          <p className="text-sm text-destructive" role="alert">
            {errors.phone.message}
          </p>
        ) : null}
      </div>

      <div className="space-y-2">
        <label className="flex cursor-pointer items-start gap-3 text-sm text-foreground">
          <input
            type="checkbox"
            className="mt-1 size-4 rounded border-border text-primary focus-visible:ring-2 focus-visible:ring-ring/50"
            aria-invalid={Boolean(errors.dataConsentGranted)}
            {...register("dataConsentGranted")}
          />
          <span>
            Acepto el tratamiento de mis datos personales según la política de
            privacidad.
            <RequiredMark />
          </span>
        </label>
        {errors.dataConsentGranted ? (
          <p className="text-sm text-destructive" role="alert">
            {errors.dataConsentGranted.message}
          </p>
        ) : null}
      </div>

      <div className="space-y-2">
        <label className="flex cursor-pointer items-start gap-3 text-sm text-foreground">
          <input
            type="checkbox"
            className="mt-1 size-4 rounded border-border text-primary focus-visible:ring-2 focus-visible:ring-ring/50"
            {...register("consentAggregateGranted")}
          />
          <span>
            Quiero aportar mis datos de forma anónima para comparativos de
            costos
          </span>
        </label>
      </div>

      {submitError ? (
        <p
          className="rounded-lg bg-destructive/10 px-3 py-2 text-sm text-destructive"
          role="alert"
        >
          {submitError}
        </p>
      ) : null}

      <Button
        type="submit"
        size="lg"
        className="w-full"
        disabled={isSubmitting || catalogDisabled}
      >
        {isSubmitting ? "Guardando…" : "Continuar"}
      </Button>
    </form>
  );
}
