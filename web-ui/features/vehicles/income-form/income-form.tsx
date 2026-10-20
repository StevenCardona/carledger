"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleIncome } from "@/features/vehicles/api/create-vehicle-income";
import {
  VEHICLE_ACTIVITIES_QUERY_KEY,
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_INCOMES_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/constants/query-keys";
import { IncomeFormView } from "@/features/vehicles/income-form/income-form.view";
import { useVehicleActivities } from "@/features/vehicles/income-form/hooks/use-vehicle-activities";
import {
  emptyIncomeFormValues,
  incomeFormSchema,
  type IncomeFormValues,
} from "@/features/vehicles/types/income-form-schema";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IIncomeFormProps {
  vehicleId: string;
  onClose: () => void;
}

/**
 * Smart income form for the detail dialog: activities + POST incomes.
 */
export function IncomeForm({
  vehicleId,
  onClose,
}: IIncomeFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [hydrated, setHydrated] = useState(false);

  const detailQuery = useVehicleDetail(vehicleId, true);
  const activitiesQuery = useVehicleActivities(vehicleId, true);

  const {
    register,
    handleSubmit,
    reset,
    setError,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<IncomeFormValues>({
    resolver: zodResolver(incomeFormSchema),
    defaultValues: emptyIncomeFormValues(),
    mode: "onSubmit",
  });

  useEffect(() => {
    if (!activitiesQuery.data || hydrated) {
      return;
    }
    const current =
      activitiesQuery.data.find((activity) => activity.endedOn === null) ??
      activitiesQuery.data[0];
    reset(emptyIncomeFormValues(current?.id ?? ""));
    setHydrated(true);
  }, [activitiesQuery.data, hydrated, reset]);

  const saveMutation = useMutation({
    mutationFn: (values: IncomeFormValues) => {
      const amount = Number(values.amount.replace(",", "."));
      const description = values.description?.trim();
      return createVehicleIncome(vehicleId, {
        amount,
        currency: "COP",
        date: values.date,
        period: values.period,
        description: description ? description : null,
        activityId: values.activityId,
        odometer: null,
      });
    },
  });

  async function onSubmit(values: IncomeFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await saveMutation.mutateAsync(values);
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: VEHICLE_INCOMES_QUERY_KEY }),
        queryClient.invalidateQueries({ queryKey: VEHICLE_DETAIL_QUERY_KEY }),
        queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY }),
        queryClient.invalidateQueries({
          queryKey: VEHICLE_ACTIVITIES_QUERY_KEY,
        }),
      ]);
      toast.success("Ingreso registrado");
      onClose();
    } catch (error) {
      if (
        error instanceof ApiRequestError &&
        error.code === "ACTIVITY_NOT_FOUND"
      ) {
        setError("activityId", {
          type: "server",
          message: "El vehículo no tiene una actividad vigente.",
        });
        setSubmitError(
          "Define o selecciona una actividad del vehículo e intenta de nuevo.",
        );
        return;
      }
      if (
        error instanceof ApiRequestError &&
        error.code === "ACTIVITY_INVALID"
      ) {
        setError("activityId", {
          type: "server",
          message: "La actividad no pertenece a este vehículo.",
        });
        setSubmitError("Selecciona una actividad válida del vehículo.");
        return;
      }
      setSubmitError(
        error instanceof Error
          ? error.message
          : "No se pudo registrar el ingreso.",
      );
    }
  }

  const catalogStatus = useMemo((): "loading" | "success" | "error" => {
    if (activitiesQuery.isLoading || detailQuery.isLoading) {
      return "loading";
    }
    if (activitiesQuery.isError || detailQuery.isError) {
      return "error";
    }
    if (activitiesQuery.isSuccess && detailQuery.isSuccess) {
      return "success";
    }
    return "loading";
  }, [
    activitiesQuery.isError,
    activitiesQuery.isLoading,
    activitiesQuery.isSuccess,
    detailQuery.isError,
    detailQuery.isLoading,
    detailQuery.isSuccess,
  ]);

  const catalogErrorMessage = useMemo(() => {
    if (detailQuery.isError) {
      return detailQuery.error instanceof Error
        ? detailQuery.error.message
        : "No se pudo cargar el vehículo.";
    }
    if (activitiesQuery.isError) {
      return activitiesQuery.error instanceof Error
        ? activitiesQuery.error.message
        : "No se pudieron cargar las actividades.";
    }
    return undefined;
  }, [
    activitiesQuery.error,
    activitiesQuery.isError,
    detailQuery.error,
    detailQuery.isError,
  ]);

  const vehicleLabel = useMemo(() => {
    const detail = detailQuery.data;
    if (!detail) {
      return "el vehículo";
    }
    const name = [detail.makeName, detail.modelName].filter(Boolean).join(" ");
    return name || detail.plate || "el vehículo";
  }, [detailQuery.data]);

  function onRetryCatalog(): void {
    void detailQuery.refetch();
    void activitiesQuery.refetch();
  }

  return (
    <IncomeFormView
      vehicleLabel={vehicleLabel}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      activities={activitiesQuery.data ?? []}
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
