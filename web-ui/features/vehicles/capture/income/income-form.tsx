"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleIncome } from "@/features/vehicles/capture/income/api/create-vehicle-income";
import { updateIncome } from "@/features/vehicles/shared/api/update-income";
import { createVehicleIncomeSchedule } from "@/features/vehicles/shared/api/create-vehicle-income-schedule";
import { invalidateVehicleQueries } from "@/features/vehicles/shared/lib/invalidate-vehicle-queries";
import { IncomeFormView } from "@/features/vehicles/capture/income/income-form.view";
import {
  emptyIncomeFormValues,
  incomeFormSchema,
  type IncomeFormValues,
} from "@/features/vehicles/capture/income/types/income-form-schema";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";
import { useVehicleLabel } from "@/features/vehicles/shared/hooks/use-vehicle-label";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";

interface IIncomeFormProps {
  vehicleId: string;
  onClose: () => void;
  initialIncome?: IVehicleIncomeApiItem | null;
}

/**
 * Smart income form: one-off income or repeating schedule (B-07).
 */
export function IncomeForm({
  vehicleId,
  onClose,
  initialIncome = null,
}: IIncomeFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [hydrated, setHydrated] = useState(false);
  const isEdit = Boolean(initialIncome);

  const detailQuery = useVehicleDetail(vehicleId, true);

  const {
    register,
    handleSubmit,
    reset,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<IncomeFormValues>({
    resolver: zodResolver(incomeFormSchema),
    defaultValues: emptyIncomeFormValues(),
    mode: "onSubmit",
  });

  useEffect(() => {
    if (hydrated) {
      return;
    }
    if (initialIncome) {
      reset({
        amount: String(initialIncome.amount),
        date: initialIncome.date,
        description: initialIncome.description ?? "",
        repeats: false,
        frequency: "daily",
        endsOn: "",
      });
      setHydrated(true);
      return;
    }
    if (!detailQuery.data) {
      return;
    }
    reset(emptyIncomeFormValues());
    setHydrated(true);
  }, [detailQuery.data, hydrated, initialIncome, reset]);

  const saveMutation = useMutation({
    mutationFn: async (values: IncomeFormValues): Promise<void> => {
      const amount = Number(values.amount.replace(",", "."));
      const description = values.description?.trim();
      if (!isEdit && values.repeats) {
        await createVehicleIncomeSchedule(vehicleId, {
          amount,
          currency: "COP",
          description: description ? description : "Ingreso",
          frequency: values.frequency,
          startsOn: values.date,
          endsOn: values.endsOn?.trim() ? values.endsOn.trim() : null,
        });
        return;
      }
      const body = {
        amount,
        currency: "COP" as const,
        date: values.date,
        description: description ? description : "Ingreso",
        activityId: null as string | null,
        period: null as string | null,
        odometer: null as number | null,
      };
      if (initialIncome) {
        await updateIncome(initialIncome.id, body);
        return;
      }
      await createVehicleIncome(vehicleId, body);
    },
  });

  async function onSubmit(values: IncomeFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await saveMutation.mutateAsync(values);
      await invalidateVehicleQueries(queryClient);
      const successMessage = isEdit
        ? "Ingreso actualizado"
        : values.repeats
          ? "Ingreso repetido creado"
          : "Ingreso registrado";
      toast.success(successMessage);
      onClose();
    } catch (error) {
      setSubmitError(
        error instanceof Error
          ? error.message
          : isEdit
            ? "No se pudo actualizar el ingreso."
            : "No se pudo registrar el ingreso.",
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

  return (
    <IncomeFormView
      vehicleLabel={vehicleLabel}
      mode={isEdit ? "edit" : "create"}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      catalogStatus={catalogStatus}
      catalogErrorMessage={catalogErrorMessage}
      onRetryCatalog={() => {
        void detailQuery.refetch();
      }}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      onCancel={onClose}
    />
  );
}
