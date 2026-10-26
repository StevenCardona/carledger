"use client";

import { useEffect, useMemo, useRef, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createProvider } from "@/features/providers/api/create-provider";
import { createVehicleFuelLog } from "@/features/vehicles/capture/fuel/api/create-vehicle-fuel-log";
import { updateFuelLog } from "@/features/vehicles/capture/fuel/api/update-fuel-log";
import { invalidateVehicleQueries } from "@/features/vehicles/shared/lib/invalidate-vehicle-queries";
import { FuelFormView } from "@/features/vehicles/capture/fuel/fuel-form.view";
import {
  computePricePerGallon,
  emptyFuelFormValues,
  fuelFormSchema,
  mapVehicleFuelTypeToLogType,
  type FuelFormValues,
} from "@/features/vehicles/capture/fuel/types/fuel-form-schema";
import type { IVehicleFuelLogApiItem } from "@/features/vehicles/shared/types/vehicle-fuel-log";
import { useVehicleLabel } from "@/features/vehicles/shared/hooks/use-vehicle-label";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { useCurrentUser } from "@/features/onboarding/hooks/use-current-user";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IFuelFormProps {
  vehicleId: string;
  onClose: () => void;
  initialFuelLog?: IVehicleFuelLogApiItem | null;
}

/**
 * Smart fuel form: POST or PUT fuel-logs.
 */
export function FuelForm({
  vehicleId,
  onClose,
  initialFuelLog = null,
}: IFuelFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [softWarning, setSoftWarning] = useState<string | null>(null);
  const skipSoftCheck = useRef(false);
  const [hydrated, setHydrated] = useState(false);
  const isEdit = Boolean(initialFuelLog);

  const detailQuery = useVehicleDetail(vehicleId, true);
  const userQuery = useCurrentUser();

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

  const amount = watch("amount");
  const gallons = watch("gallons");
  const pricePerGallon = useMemo(
    () => computePricePerGallon(amount, gallons),
    [amount, gallons],
  );

  useEffect(() => {
    if (hydrated) {
      return;
    }
    if (initialFuelLog) {
      reset({
        amount: String(initialFuelLog.amount),
        gallons: String(initialFuelLog.gallons),
        date: initialFuelLog.date,
        odometer: String(initialFuelLog.odometer),
        fuelType: mapVehicleFuelTypeToLogType(initialFuelLog.fuelType),
        isFullTank: initialFuelLog.isFullTank,
        stationName: "",
        stationProviderId: initialFuelLog.stationProviderId ?? "",
      });
      setHydrated(true);
      return;
    }
    if (!detailQuery.data) {
      return;
    }
    reset(
      emptyFuelFormValues(
        detailQuery.data.currentOdometer,
        mapVehicleFuelTypeToLogType(detailQuery.data.fuelType),
      ),
    );
    setHydrated(true);
  }, [detailQuery.data, hydrated, initialFuelLog, reset]);

  const saveMutation = useMutation({
    mutationFn: async (values: FuelFormValues) => {
      let stationProviderId = values.stationProviderId?.trim() || null;
      const stationName = values.stationName?.trim();
      if (!stationProviderId && stationName) {
        try {
          const provider = await createProvider({
            type: "fuel_station",
            name: stationName,
            cityId: userQuery.data?.cityId ?? null,
          });
          stationProviderId = provider.id;
        } catch {
          // Station catalog is best-effort; fuel log still saves.
        }
      }
      const gallonsValue = Number(values.gallons.replace(",", "."));
      const amountValue = Number(values.amount.replace(",", "."));
      const odometer = Number(values.odometer);
      const body = {
        date: values.date,
        odometer,
        gallons: gallonsValue,
        amount: amountValue,
        isFullTank: values.isFullTank,
        fuelType: values.fuelType,
        stationProviderId,
      };
      if (initialFuelLog) {
        return updateFuelLog(initialFuelLog.id, body);
      }
      return createVehicleFuelLog(vehicleId, body);
    },
  });

  async function persist(values: FuelFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await saveMutation.mutateAsync(values);
      await invalidateVehicleQueries(queryClient);
      toast.success(isEdit ? "Tanqueo actualizado" : "Tanqueo registrado");
      onClose();
    } catch (error) {
      if (
        error instanceof ApiRequestError &&
        error.code === "ODOMETER_REGRESSION"
      ) {
        const current = detailQuery.data?.currentOdometer ?? 0;
        setError("odometer", {
          type: "server",
          message: `El kilometraje no puede ser menor a ${current.toLocaleString("es-CO")} km, el último que registraste.`,
        });
        setSubmitError("Corrige el kilometraje e intenta de nuevo.");
        return;
      }
      setSubmitError(
        error instanceof Error
          ? error.message
          : isEdit
            ? "No se pudo actualizar el tanqueo."
            : "No se pudo registrar el tanqueo.",
      );
    }
  }

  async function onSubmit(values: FuelFormValues): Promise<void> {
    const price = computePricePerGallon(values.amount, values.gallons);
    if (
      !skipSoftCheck.current &&
      price != null &&
      (price < 5000 || price > 40000)
    ) {
      setSoftWarning(
        "El precio por galón parece fuera de lo normal. Revisa el valor y los galones.",
      );
      return;
    }
    skipSoftCheck.current = false;
    setSoftWarning(null);
    await persist(values);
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

  return (
    <FuelFormView
      vehicleLabel={vehicleLabel}
      mode={isEdit ? "edit" : "create"}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      pricePerGallon={pricePerGallon}
      catalogStatus={catalogStatus}
      catalogErrorMessage={catalogErrorMessage}
      onRetryCatalog={() => {
        void detailQuery.refetch();
      }}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      softWarning={softWarning}
      onDismissSoftWarning={() => {
        setSoftWarning(null);
        skipSoftCheck.current = true;
      }}
      onSaveAnyway={() => {
        skipSoftCheck.current = true;
        void handleSubmit(onSubmit)();
      }}
      stationCityId={userQuery.data?.cityId ?? null}
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      onCancel={onClose}
    />
  );
}
