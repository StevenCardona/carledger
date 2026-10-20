"use client";

import { useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleReminder } from "@/features/vehicles/reminders/api/create-vehicle-reminder";
import {
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_REMINDERS_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { ReminderFormView } from "@/features/vehicles/reminders/reminder-form.view";
import {
  emptyReminderFormValues,
  reminderFormSchema,
  type ReminderFormValues,
} from "@/features/vehicles/reminders/types/reminder-form-schema";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IReminderFormProps {
  vehicleId: string;
  onClose: () => void;
}

/**
 * Smart reminder form: RHF+Zod and POST /vehicles/{id}/reminders.
 */
export function ReminderForm({
  vehicleId,
  onClose,
}: IReminderFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const detailQuery = useVehicleDetail(vehicleId, true);

  const {
    register,
    handleSubmit,
    watch,
    setValue,
    setError,
    formState: { errors, isSubmitting },
  } = useForm<ReminderFormValues>({
    resolver: zodResolver(reminderFormSchema),
    defaultValues: emptyReminderFormValues(),
    mode: "onSubmit",
  });

  const saveMutation = useMutation({
    mutationFn: (values: ReminderFormValues) => {
      const dueDate = values.dueDate?.trim() ? values.dueDate.trim() : null;
      const odometerRaw = values.dueOdometer?.trim() ?? "";
      const dueOdometer =
        odometerRaw.length > 0
          ? Number(odometerRaw.replace(",", "."))
          : null;
      const notes = values.notes?.trim();
      return createVehicleReminder(vehicleId, {
        type: values.type,
        dueDate,
        dueOdometer,
        notes: notes ? notes : null,
      });
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: [...VEHICLE_REMINDERS_QUERY_KEY, vehicleId],
      });
      await queryClient.invalidateQueries({
        queryKey: [...VEHICLE_DETAIL_QUERY_KEY, vehicleId],
      });
      toast.success("Recordatorio creado.");
      onClose();
    },
    onError: (error) => {
      if (error instanceof ApiRequestError) {
        if (error.code === "ODOMETER_REGRESSION") {
          setError("dueOdometer", {
            message: "El km debe ser mayor o igual al odómetro actual.",
          });
          return;
        }
        if (error.code === "TRIGGER_REQUIRED") {
          setError("dueDate", {
            message: "Indica una fecha o un odómetro.",
          });
          return;
        }
        setSubmitError(error.message);
        return;
      }
      setSubmitError("No se pudo crear el recordatorio.");
    },
  });

  const vehicleLabel = detailQuery.data
    ? `${detailQuery.data.makeName} ${detailQuery.data.modelName}`
    : "el vehículo";
  const currentOdometerLabel = detailQuery.data
    ? `${new Intl.NumberFormat("es-CO").format(detailQuery.data.currentOdometer)} km`
    : "—";

  return (
    <ReminderFormView
      vehicleLabel={vehicleLabel}
      currentOdometerLabel={currentOdometerLabel}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      onSubmit={handleSubmit((values) => {
        setSubmitError(null);
        const current = detailQuery.data?.currentOdometer;
        const odometerRaw = values.dueOdometer?.trim() ?? "";
        if (odometerRaw && current != null) {
          const parsed = Number(odometerRaw.replace(",", "."));
          if (Number.isFinite(parsed) && parsed < current) {
            setError("dueOdometer", {
              message: "El km debe ser mayor o igual al odómetro actual.",
            });
            return;
          }
        }
        saveMutation.mutate(values);
      })}
      onCancel={onClose}
    />
  );
}
