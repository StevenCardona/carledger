"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleFuelLog } from "@/features/vehicles/capture/fuel/api/create-vehicle-fuel-log";
import { invalidateVehicleQueries } from "@/features/vehicles/shared/lib/invalidate-vehicle-queries";
import { FuelFormView } from "@/features/vehicles/capture/fuel/fuel-form.view";
import {
  computeFuelAmountPreview,
  emptyFuelFormValues,
  fuelFormSchema,
  mapVehicleFuelTypeToLogType,
  type FuelFormValues,
} from "@/features/vehicles/capture/fuel/types/fuel-form-schema";
import { useVehicleLabel } from "@/features/vehicles/shared/hooks/use-vehicle-label";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IFuelFormProps {
  vehicleId: string;
  onClose: () => void;
}

/**
 * Smart fuel form for the detail dialog: POST fuel-logs.
 */
export function FuelForm({
  vehicleId,
  onClose,
}: IFuelFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [hydrated, setHydrated] = useState(false);

  const detailQuery = useVehicleDetail(vehicleId, true);

  const {
    register,
    handleSubmit,
    reset,
    setError,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<FuelFormValues>({
    resolver: zodResolver(fuelFormSchema),
    defaultValues: emptyFuelFormValues(),
    mode: "onSubmit",
  });

  const gallons = watch("gallons");
  const pricePerGallon = watch("pricePerGallon");
  const totalPreview = useMemo(
    () => computeFuelAmountPreview(gallons, pricePerGallon),
    [gallons, pricePerGallon],
  );

  useEffect(() => {
    if (!detailQuery.data || hydrated) {
      return;
    }
    reset(
      emptyFuelFormValues(
        detailQuery.data.currentOdometer,
        mapVehicleFuelTypeToLogType(detailQuery.data.fuelType),
      ),
    );
    setHydrated(true);
  }, [detailQuery.data, hydrated, reset]);

  const saveMutation = useMutation({
    mutationFn: (values: FuelFormValues) => {
      const gallonsValue = Number(values.gallons.replace(",", "."));
      const priceValue = Number(values.pricePerGallon.replace(",", "."));
      const odometer = Number(values.odometer);
      return createVehicleFuelLog(vehicleId, {
        date: values.date,
        odometer,
        gallons: gallonsValue,
        pricePerGallon: priceValue,
        isFullTank: values.isFullTank,
        fuelType: values.fuelType,
      });
    },
  });

  async function onSubmit(values: FuelFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await saveMutation.mutateAsync(values);
      await invalidateVehicleQueries(queryClient);
      toast.success("Tanqueo registrado");
      onClose();
    } catch (error) {
      if (
        error instanceof ApiRequestError &&
        error.code === "ODOMETER_REGRESSION"
      ) {
        setError("odometer", {
          type: "server",
          message:
            "El odómetro no puede ser menor al odómetro actual del vehículo.",
        });
        setSubmitError(
          "Corrige el odómetro e intenta de nuevo. Debe ser igual o mayor al kilometraje actual.",
        );
        return;
      }
      setSubmitError(
        error instanceof Error
          ? error.message
          : "No se pudo registrar el tanqueo.",
      );
    }
  }

  const catalogStatus = useMemo((): "loading" | "success" | "error" => {
    if (detailQuery.isLoading) {
      return "loading";
    }
    if (detailQuery.isError) {
      return "error";
    }
    if (detailQuery.isSuccess) {
      return "success";
    }
    return "loading";
  }, [detailQuery.isError, detailQuery.isLoading, detailQuery.isSuccess]);

  const catalogErrorMessage = useMemo(() => {
    if (detailQuery.isError) {
      return detailQuery.error instanceof Error
        ? detailQuery.error.message
        : "No se pudo cargar el vehículo.";
    }
    return undefined;
  }, [detailQuery.error, detailQuery.isError]);

  const vehicleLabel = useVehicleLabel(detailQuery.data);

  function onRetryCatalog(): void {
    void detailQuery.refetch();
  }

  return (
    <FuelFormView
      vehicleLabel={vehicleLabel}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      totalPreview={totalPreview}
      catalogStatus={catalogStatus}
      catalogErrorMessage={catalogErrorMessage}
      onRetryCatalog={onRetryCatalog}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      onCancel={onClose}
    />
  );
}
