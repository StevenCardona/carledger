"use client";

import type { JSX } from "react";
import type {
  FieldErrors,
  UseFormRegister,
  UseFormWatch,
} from "react-hook-form";
import { ArrowLeft, ArrowRight, Bike, Car, X } from "lucide-react";
import Link from "next/link";

import type { ICatalogCity } from "@/features/onboarding/types/catalog-city";
import type {
  ICatalogMake,
  ICatalogModel,
  ICatalogServiceType,
  ICatalogTrim,
  ICatalogVehicleClass,
} from "@/features/vehicles/vehicle-form/types/catalog";
import {
  ACTIVITY_TYPE_OPTIONS,
  FUEL_TYPE_OPTIONS,
  VEHICLE_FORM_STEPS,
  fuelTypeLabel,
  type VehicleFormStepId,
  type VehicleFormValues,
} from "@/features/vehicles/vehicle-form/types/vehicle-form-schema";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { RequiredMark } from "@/shared/components/field-label";
import { PageHeader } from "@/shared/components/page-header";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";
import { cn } from "@/lib/utils";

export interface IVehicleFormViewProps {
  mode: "create" | "edit";
  step: VehicleFormStepId;
  onStepChange: (step: VehicleFormStepId) => void;
  register: UseFormRegister<VehicleFormValues>;
  watch: UseFormWatch<VehicleFormValues>;
  errors: FieldErrors<VehicleFormValues>;
  setValue: (name: keyof VehicleFormValues, value: string) => void;
  classes: readonly ICatalogVehicleClass[];
  services: readonly ICatalogServiceType[];
  makes: readonly ICatalogMake[];
  models: readonly ICatalogModel[];
  trims: readonly ICatalogTrim[];
  cities: readonly ICatalogCity[];
  catalogStatus: "loading" | "success" | "error";
  catalogErrorMessage?: string;
  onRetryCatalog: () => void;
  isSubmitting: boolean;
  submitError: string | null;
  onSubmit: () => void;
  onCancelHref: string;
  selectedTrim: ICatalogTrim | null;
  makeName: string;
  modelName: string;
  photoPreviewUrl: string | null;
  photoError?: string | null;
  onPhotoChange: (file: File | null) => void;
}

function classIcon(code: string): JSX.Element {
  if (code.includes("moto")) {
    return <Bike className="size-6" aria-hidden />;
  }
  return <Car className="size-6" aria-hidden />;
}

/**
 * Vehicle create/edit wizard markup (Tipo → Ficha → Legal).
 */
export function VehicleFormView({
  mode,
  step,
  onStepChange,
  register,
  watch,
  errors,
  setValue,
  classes,
  services,
  makes,
  models,
  trims,
  cities,
  catalogStatus,
  catalogErrorMessage,
  onRetryCatalog,
  isSubmitting,
  submitError,
  onSubmit,
  onCancelHref,
  selectedTrim,
  makeName,
  modelName,
  photoPreviewUrl,
  photoError = null,
  onPhotoChange,
}: IVehicleFormViewProps): JSX.Element {
  const stepIndex = VEHICLE_FORM_STEPS.findIndex((item) => item.id === step);
  const values = watch();
  const plate = values.plate?.trim() || "—";
  const odometerLabel = values.currentOdometer
    ? new Intl.NumberFormat("es-CO").format(Number(values.currentOdometer) || 0)
    : "0";

  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <PageHeader
        title={mode === "create" ? "Datos del vehículo" : "Editar vehículo"}
        description={
          mode === "create"
            ? "Completa la ficha técnica para sincronizar historial y métricas."
            : "Actualiza la ficha del vehículo. Los cambios se guardan en el API."
        }
        actions={
          mode === "edit" ? (
            <Button asChild variant="outline" className="gap-1.5 text-muted-foreground">
              <Link href={onCancelHref}>
                <ArrowLeft className="size-4" aria-hidden />
                Volver al detalle
              </Link>
            </Button>
          ) : (
            <Button asChild variant="destructive" className="gap-1.5">
              <Link href={onCancelHref}>
                <X className="size-4" aria-hidden />
                Cancelar
              </Link>
            </Button>
          )
        }
      />

      <nav aria-label="Pasos del formulario" className="flex flex-wrap gap-2">
        {VEHICLE_FORM_STEPS.map((item, index) => {
          const active = item.id === step;
          const done = index < stepIndex;
          return (
            <button
              key={item.id}
              type="button"
              onClick={() => onStepChange(item.id)}
              className={cn(
                "rounded-full px-3.5 py-1.5 text-sm font-medium transition-colors",
                active
                  ? "bg-primary text-primary-foreground"
                  : done
                    ? "border border-primary/40 bg-primary/10 text-primary"
                    : "border border-border bg-card text-muted-foreground",
              )}
            >
              {index + 1}. {item.label}
            </button>
          );
        })}
      </nav>

      {catalogStatus === "loading" ? (
        <div className="grid gap-4 lg:grid-cols-[minmax(0,1fr)_280px]">
          <Skeleton className="h-96 w-full rounded-2xl" />
          <Skeleton className="h-80 w-full rounded-2xl" />
        </div>
      ) : null}

      {catalogStatus === "error" ? (
        <div className="rounded-2xl border border-border bg-card p-6 text-sm">
          <p className="font-medium text-foreground">
            No se pudo cargar el catálogo.
          </p>
          <p className="mt-1 text-muted-foreground">
            {catalogErrorMessage ?? "Intenta de nuevo."}
          </p>
          <Button type="button" className="mt-4" onClick={onRetryCatalog}>
            Reintentar
          </Button>
        </div>
      ) : null}

      {catalogStatus === "success" ? (
        <div className="grid gap-6 lg:grid-cols-[minmax(0,1fr)_280px]">
          <form
            className="space-y-4 rounded-2xl border border-border bg-card p-4 shadow-sm sm:p-5"
            onSubmit={(event) => {
              event.preventDefault();
              if (step !== "legal") {
                return;
              }
              onSubmit();
            }}
            noValidate
          >
            {step === "type" ? (
              <section className="space-y-3">
                <div>
                  <h2 className="text-lg font-semibold text-foreground">
                    Tipo de vehículo
                  </h2>
                  <p className="mt-0.5 text-sm text-muted-foreground">
                    Clase física y tipo de servicio, por separado.
                    <span className="sr-only"> Los campos con asterisco son obligatorios.</span>
                  </p>
                </div>
                <p className="text-sm font-medium text-foreground">
                  Clase
                  <RequiredMark />
                </p>
                <div className="grid gap-2 sm:grid-cols-2">
                  {classes.map((item) => {
                    const selected = values.vehicleClassId === item.id;
                    return (
                      <button
                        key={item.id}
                        type="button"
                        onClick={() => setValue("vehicleClassId", item.id)}
                        className={cn(
                          "flex items-center gap-3 rounded-xl border px-3 py-2.5 text-left transition-colors",
                          selected
                            ? "border-primary bg-primary/5 text-foreground"
                            : "border-border bg-background text-muted-foreground hover:border-primary/40",
                        )}
                      >
                        {classIcon(item.code)}
                        <span className="font-medium">{item.name}</span>
                      </button>
                    );
                  })}
                </div>
                {errors.vehicleClassId ? (
                  <p className="text-sm text-destructive">
                    {errors.vehicleClassId.message}
                  </p>
                ) : null}

                <div className="space-y-1.5">
                  <label
                    htmlFor="serviceTypeId"
                    className="block text-sm font-medium"
                  >
                    Tipo de servicio
                    <RequiredMark />
                  </label>
                  <select
                    id="serviceTypeId"
                    className={formFieldClassName}
                    aria-invalid={Boolean(errors.serviceTypeId)}
                    {...register("serviceTypeId")}
                  >
                    <option value="">Selecciona un servicio</option>
                    {services.map((item) => (
                      <option key={item.id} value={item.id}>
                        {item.name}
                      </option>
                    ))}
                  </select>
                  {errors.serviceTypeId ? (
                    <p className="text-sm text-destructive">
                      {errors.serviceTypeId.message}
                    </p>
                  ) : null}
                </div>
              </section>
            ) : null}

            {step === "specs" ? (
              <section className="space-y-3">
                <div>
                  <h2 className="text-lg font-semibold text-foreground">
                    Ficha del vehículo
                  </h2>
                  <p className="mt-0.5 text-sm text-muted-foreground">
                    Identidad, odómetro y cómo lo usas.
                    <span className="sr-only">
                      {" "}
                      Los campos con asterisco son obligatorios.
                    </span>
                  </p>
                </div>

                <div className="grid gap-3 sm:grid-cols-2">
                  <div className="space-y-1.5">
                    <label htmlFor="plate" className="block text-sm font-medium">
                      Placa
                      <RequiredMark />
                    </label>
                    <input
                      id="plate"
                      className={cn(formFieldClassName, "uppercase")}
                      autoComplete="off"
                      aria-invalid={Boolean(errors.plate)}
                      {...register("plate")}
                    />
                    {errors.plate ? (
                      <p className="text-sm text-destructive">
                        {errors.plate.message}
                      </p>
                    ) : null}
                  </div>
                  <div className="space-y-1.5">
                    <label
                      htmlFor="modelYear"
                      className="block text-sm font-medium"
                    >
                      Año modelo
                      <RequiredMark />
                    </label>
                    <input
                      id="modelYear"
                      type="number"
                      className={formFieldClassName}
                      aria-invalid={Boolean(errors.modelYear)}
                      {...register("modelYear")}
                    />
                    {errors.modelYear ? (
                      <p className="text-sm text-destructive">
                        {errors.modelYear.message}
                      </p>
                    ) : null}
                  </div>
                  <div className="space-y-1.5">
                    <label htmlFor="makeId" className="block text-sm font-medium">
                      Marca
                      <RequiredMark />
                    </label>
                    <select
                      id="makeId"
                      className={formFieldClassName}
                      aria-invalid={Boolean(errors.makeId)}
                      {...register("makeId")}
                    >
                      <option value="">Selecciona marca</option>
                      {makes.map((item) => (
                        <option key={item.id} value={item.id}>
                          {item.name}
                        </option>
                      ))}
                    </select>
                    {errors.makeId ? (
                      <p className="text-sm text-destructive">
                        {errors.makeId.message}
                      </p>
                    ) : null}
                  </div>
                  <div className="space-y-1.5">
                    <label
                      htmlFor="modelId"
                      className="block text-sm font-medium"
                    >
                      Modelo
                      <RequiredMark />
                    </label>
                    <select
                      id="modelId"
                      className={formFieldClassName}
                      disabled={!values.makeId}
                      aria-invalid={Boolean(errors.modelId)}
                      {...register("modelId")}
                    >
                      <option value="">Selecciona modelo</option>
                      {models.map((item) => (
                        <option key={item.id} value={item.id}>
                          {item.name}
                        </option>
                      ))}
                    </select>
                    {errors.modelId ? (
                      <p className="text-sm text-destructive">
                        {errors.modelId.message}
                      </p>
                    ) : null}
                  </div>
                  <div className="space-y-1.5">
                    <label htmlFor="trimId" className="block text-sm font-medium">
                      Versión (opcional)
                    </label>
                    <select
                      id="trimId"
                      className={formFieldClassName}
                      disabled={!values.modelId}
                      {...register("trimId")}
                    >
                      <option value="">Sin versión</option>
                      {trims.map((item) => (
                        <option key={item.id} value={item.id}>
                          {item.name}
                        </option>
                      ))}
                    </select>
                    <p className="text-xs text-muted-foreground">
                      XEI, GLX… Sin versión, elige el combustible a mano.
                    </p>
                  </div>
                  <div className="space-y-1.5">
                    <label
                      htmlFor="fuelType"
                      className="block text-sm font-medium"
                    >
                      Combustible
                      <RequiredMark />
                    </label>
                    {selectedTrim?.fuelType ? (
                      <>
                        <input type="hidden" {...register("fuelType")} />
                        <input
                          id="fuelType"
                          className={formFieldClassName}
                          readOnly
                          value={fuelTypeLabel(values.fuelType)}
                        />
                      </>
                    ) : (
                      <select
                        id="fuelType"
                        className={formFieldClassName}
                        aria-invalid={Boolean(errors.fuelType)}
                        {...register("fuelType")}
                      >
                        <option value="">Selecciona combustible</option>
                        {FUEL_TYPE_OPTIONS.map((option) => (
                          <option key={option.value} value={option.value}>
                            {option.label}
                          </option>
                        ))}
                      </select>
                    )}
                    {errors.fuelType ? (
                      <p className="text-sm text-destructive">
                        {errors.fuelType.message}
                      </p>
                    ) : null}
                  </div>
                  <div className="space-y-1.5">
                    <label
                      htmlFor="currentOdometer"
                      className="block text-sm font-medium"
                    >
                      Odómetro (km)
                      <RequiredMark />
                    </label>
                    <input
                      id="currentOdometer"
                      type="number"
                      min={0}
                      className={formFieldClassName}
                      aria-invalid={Boolean(errors.currentOdometer)}
                      {...register("currentOdometer")}
                    />
                    {errors.currentOdometer ? (
                      <p className="text-sm text-destructive">
                        {errors.currentOdometer.message}
                      </p>
                    ) : null}
                  </div>
                </div>

                <div className="border-t border-border pt-3">
                  <h3 className="text-sm font-semibold text-foreground">
                    Actividad
                  </h3>
                  <p className="mt-0.5 text-xs text-muted-foreground">
                    En edición, un cambio abre una nueva actividad.
                  </p>
                  <div className="mt-2 grid gap-3 sm:grid-cols-2">
                    <div className="space-y-1.5">
                      <label
                        htmlFor="activityType"
                        className="block text-sm font-medium"
                      >
                        Tipo de actividad
                        <RequiredMark />
                      </label>
                      <select
                        id="activityType"
                        className={formFieldClassName}
                        aria-invalid={Boolean(errors.activityType)}
                        {...register("activityType")}
                      >
                        {ACTIVITY_TYPE_OPTIONS.map((option) => (
                          <option key={option.value} value={option.value}>
                            {option.label}
                          </option>
                        ))}
                      </select>
                      {errors.activityType ? (
                        <p className="text-sm text-destructive">
                          {errors.activityType.message}
                        </p>
                      ) : null}
                    </div>
                    <div className="space-y-1.5">
                      <label
                        htmlFor="activityStartedOn"
                        className="block text-sm font-medium"
                      >
                        Fecha de inicio
                        <RequiredMark />
                      </label>
                      <input
                        id="activityStartedOn"
                        type="date"
                        className={formFieldClassName}
                        aria-invalid={Boolean(errors.activityStartedOn)}
                        {...register("activityStartedOn")}
                      />
                      {errors.activityStartedOn ? (
                        <p className="text-sm text-destructive">
                          {errors.activityStartedOn.message}
                        </p>
                      ) : null}
                    </div>
                    <div className="space-y-1.5 sm:col-span-2">
                      <label
                        htmlFor="platformOrClient"
                        className="block text-sm font-medium"
                      >
                        Plataforma o cliente (opcional)
                      </label>
                      <input
                        id="platformOrClient"
                        className={formFieldClassName}
                        {...register("platformOrClient")}
                      />
                    </div>
                  </div>
                </div>
              </section>
            ) : null}

            {step === "legal" ? (
              <section className="space-y-3">
                <div>
                  <h2 className="text-lg font-semibold text-foreground">
                    Datos opcionales
                  </h2>
                  <p className="mt-0.5 text-sm text-muted-foreground">
                    No bloquean el alta. Útiles para economía y pico y placa.
                  </p>
                </div>
                <div className="grid gap-3 sm:grid-cols-2">
                  <div className="space-y-1.5">
                    <label
                      htmlFor="purchaseDate"
                      className="block text-sm font-medium"
                    >
                      Fecha de compra
                    </label>
                    <input
                      id="purchaseDate"
                      type="date"
                      className={formFieldClassName}
                      {...register("purchaseDate")}
                    />
                  </div>
                  <div className="space-y-1.5">
                    <label
                      htmlFor="purchasePriceAmount"
                      className="block text-sm font-medium"
                    >
                      Precio de compra (COP)
                    </label>
                    <input
                      id="purchasePriceAmount"
                      type="number"
                      min={0}
                      className={formFieldClassName}
                      {...register("purchasePriceAmount")}
                    />
                  </div>
                  <div className="space-y-1.5">
                    <label
                      htmlFor="registrationCityId"
                      className="block text-sm font-medium"
                    >
                      Ciudad de matrícula
                    </label>
                    <select
                      id="registrationCityId"
                      className={formFieldClassName}
                      {...register("registrationCityId")}
                    >
                      <option value="">Sin ciudad</option>
                      {cities.map((city) => (
                        <option key={city.id} value={city.id}>
                          {city.name}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="space-y-1.5">
                    <label htmlFor="color" className="block text-sm font-medium">
                      Color
                    </label>
                    <input
                      id="color"
                      className={formFieldClassName}
                      {...register("color")}
                    />
                  </div>
                  <div className="space-y-1.5 sm:col-span-2">
                    <label
                      htmlFor="vehiclePhoto"
                      className="block text-sm font-medium"
                    >
                      Foto del vehículo
                    </label>
                    <input
                      id="vehiclePhoto"
                      type="file"
                      accept="image/jpeg,image/png,image/webp"
                      className={cn(formFieldClassName, "py-2 file:mr-3")}
                      onChange={(event) => {
                        const file = event.target.files?.[0] ?? null;
                        onPhotoChange(file);
                      }}
                    />
                    <p className="text-xs text-muted-foreground">
                      Solo fotos JPG, PNG o WebP, de hasta 2 MB. Opcional; en
                      edición reemplaza la foto actual.
                    </p>
                    {photoError ? (
                      <p className="text-sm text-destructive" role="alert">
                        {photoError}
                      </p>
                    ) : null}
                  </div>
                </div>
                <input type="hidden" {...register("vin")} />
                <input type="hidden" {...register("engineNumber")} />
                <input type="hidden" {...register("chassisNumber")} />
                <input type="hidden" {...register("capacity")} />
                <input type="hidden" {...register("registrationDate")} />
              </section>
            ) : null}

            {submitError ? (
              <p className="text-sm text-destructive" role="alert">
                {submitError}
              </p>
            ) : null}

            <div className="flex flex-wrap items-center justify-between gap-3 border-t border-border pt-4">
              <Button
                type="button"
                variant="outline"
                disabled={stepIndex === 0}
                onClick={() =>
                  onStepChange(VEHICLE_FORM_STEPS[stepIndex - 1]?.id ?? "type")
                }
              >
                <ArrowLeft className="size-4" aria-hidden />
                Paso anterior
              </Button>
              {stepIndex < VEHICLE_FORM_STEPS.length - 1 ? (
                <Button
                  key={step}
                  type="button"
                  onClick={() =>
                    onStepChange(
                      VEHICLE_FORM_STEPS[stepIndex + 1]?.id ?? "legal",
                    )
                  }
                >
                  Continuar
                  <ArrowRight className="size-4" aria-hidden />
                </Button>
              ) : (
                <Button key={step} type="submit" disabled={isSubmitting}>
                  {isSubmitting
                    ? "Guardando…"
                    : mode === "create"
                      ? "Crear vehículo"
                      : "Guardar cambios"}
                </Button>
              )}
            </div>
          </form>

          <aside className="h-fit rounded-2xl border border-border bg-card p-4 shadow-sm lg:sticky lg:top-4">
            <p className="text-xs font-semibold tracking-wide text-muted-foreground uppercase">
              Vista previa
            </p>
            <div className="mt-3 overflow-hidden rounded-xl">
              <VehiclePhoto
                className="aspect-[16/10] w-full"
                src={photoPreviewUrl}
              />
            </div>
            <div className="mt-3 space-y-1">
              <p className="text-base font-semibold text-foreground">
                {makeName || modelName
                  ? `${makeName} ${modelName}`.trim()
                  : "Tu vehículo"}
              </p>
              <p className="text-sm text-muted-foreground">{plate}</p>
              <p className="text-sm text-muted-foreground">
                {values.modelYear || "—"} · {fuelTypeLabel(values.fuelType)}
                {selectedTrim?.name ? ` · ${selectedTrim.name}` : ""}
              </p>
            </div>
            <div className="mt-4 grid grid-cols-1 gap-2">
              <div className="rounded-lg bg-muted/60 px-3 py-2 text-sm">
                <p className="text-muted-foreground">Odómetro</p>
                <p className="font-medium text-foreground">{odometerLabel} km</p>
              </div>
              {selectedTrim?.officialConsumptionKmPerGallon ? (
                <div className="rounded-lg bg-muted/60 px-3 py-2 text-sm">
                  <p className="text-muted-foreground">Consumo est.</p>
                  <p className="font-medium text-foreground">
                    {selectedTrim.officialConsumptionKmPerGallon} km/gal
                  </p>
                </div>
              ) : null}
            </div>
          </aside>
        </div>
      ) : null}

      <div className="flex justify-center">
        <Button
          asChild
          variant="outline"
          className="gap-1.5 text-muted-foreground"
        >
          <Link href={APP_ROUTES.vehicles}>
            <ArrowLeft className="size-4" aria-hidden />
            Volver a la lista
          </Link>
        </Button>
      </div>
    </div>
  );
}
