"use client";

import { useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleRecurringCost } from "@/features/vehicles/reminders/api/create-vehicle-recurring-cost";
import { VEHICLE_RECURRING_COSTS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import { RecurringCostFormView } from "@/features/vehicles/reminders/recurring-cost-form.view";
import {
  emptyRecurringCostFormValues,
  recurringCostFormSchema,
  type RecurringCostFormValues,
} from "@/features/vehicles/reminders/types/recurring-cost-form-schema";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IRecurringCostFormProps {
  vehicleId: string;
  onClose: () => void;
}

/**
 * Smart recurring-cost form: RHF+Zod and POST /vehicles/{id}/recurring-costs.
 */
export function RecurringCostForm({
  vehicleId,
  onClose,
}: IRecurringCostFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const detailQuery = useVehicleDetail(vehicleId, true);

  const {
    register,
    handleSubmit,
    watch,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<RecurringCostFormValues>({
    resolver: zodResolver(recurringCostFormSchema),
    defaultValues: emptyRecurringCostFormValues(),
    mode: "onSubmit",
  });

  const saveMutation = useMutation({
    mutationFn: (values: RecurringCostFormValues) => {
      const estimatedAmount = Number(values.estimatedAmount.replace(",", "."));
      return createVehicleRecurringCost(vehicleId, {
        category: values.category,
        estimatedAmount,
        currency: "COP",
        dueDate: values.dueDate,
        frequency: values.frequency,
      });
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: [...VEHICLE_RECURRING_COSTS_QUERY_KEY, vehicleId],
      });
      toast.success("Costo recurrente creado.");
      onClose();
    },
    onError: (error) => {
      if (error instanceof ApiRequestError) {
        setSubmitError(error.message);
        return;
      }
      setSubmitError("No se pudo crear el costo recurrente.");
    },
  });

  const vehicleLabel = detailQuery.data
    ? `${detailQuery.data.makeName} ${detailQuery.data.modelName}`
    : "el vehículo";

  return (
    <RecurringCostFormView
      vehicleLabel={vehicleLabel}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      onSubmit={handleSubmit((values) => {
        setSubmitError(null);
        saveMutation.mutate(values);
      })}
      onCancel={onClose}
    />
  );
}
