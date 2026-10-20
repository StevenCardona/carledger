"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleExpense } from "@/features/vehicles/capture/expense/api/create-vehicle-expense";
import { createAttachment } from "@/features/vehicles/shared/api/create-attachment";
import { updateExpense } from "@/features/vehicles/shared/api/update-expense";
import {
  VEHICLE_ATTACHMENTS_QUERY_KEY,
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_EXPENSES_QUERY_KEY,
  VEHICLE_SUMMARY_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { ExpenseFormView } from "@/features/vehicles/capture/expense/expense-form.view";
import { useExpenseCategories } from "@/features/vehicles/capture/expense/hooks/use-expense-categories";
import {
  emptyExpenseFormValues,
  expenseFormSchema,
  type ExpenseFormValues,
} from "@/features/vehicles/capture/expense/types/expense-form-schema";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IExpenseFormProps {
  vehicleId: string;
  onClose: () => void;
  initialExpense?: IVehicleExpenseApiItem | null;
}

/**
 * Smart expense form: create or update, optional receipt photo.
 */
export function ExpenseForm({
  vehicleId,
  onClose,
  initialExpense = null,
}: IExpenseFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [hydrated, setHydrated] = useState(false);
  const isEdit = Boolean(initialExpense);

  const detailQuery = useVehicleDetail(vehicleId, true);
  const categoriesQuery = useExpenseCategories(true);

  const {
    register,
    handleSubmit,
    reset,
    setError,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<ExpenseFormValues>({
    resolver: zodResolver(expenseFormSchema),
    defaultValues: emptyExpenseFormValues(),
    mode: "onSubmit",
  });

  useEffect(() => {
    if (hydrated) {
      return;
    }
    if (initialExpense) {
      reset({
        categoryId: initialExpense.categoryId,
        amount: String(initialExpense.amount),
        date: initialExpense.date,
        odometer: String(initialExpense.odometer),
        description: initialExpense.description ?? "",
        receiptFile: undefined,
      });
      setHydrated(true);
      return;
    }
    if (!detailQuery.data) {
      return;
    }
    reset(emptyExpenseFormValues(detailQuery.data.currentOdometer));
    setHydrated(true);
  }, [detailQuery.data, hydrated, initialExpense, reset]);

  const saveMutation = useMutation({
    mutationFn: async (values: ExpenseFormValues) => {
      const amount = Number(values.amount.replace(",", "."));
      const odometer = Number(values.odometer);
      const description = values.description?.trim();
      let attachmentId = initialExpense?.attachmentId ?? null;

      const fileList = values.receiptFile as FileList | undefined;
      const file = fileList?.[0];
      if (file) {
        const uploaded = await createAttachment(vehicleId, file, "invoice");
        attachmentId = uploaded.id;
      }

      const body = {
        categoryId: values.categoryId,
        amount,
        currency: "COP" as const,
        date: values.date,
        odometer,
        description: description ? description : null,
        attachmentId,
      };

      if (initialExpense) {
        return updateExpense(initialExpense.id, body);
      }
      return createVehicleExpense(vehicleId, body);
    },
  });

  async function onSubmit(values: ExpenseFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await saveMutation.mutateAsync(values);
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: VEHICLE_EXPENSES_QUERY_KEY }),
        queryClient.invalidateQueries({ queryKey: VEHICLE_DETAIL_QUERY_KEY }),
        queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY }),
        queryClient.invalidateQueries({ queryKey: VEHICLE_SUMMARY_QUERY_KEY }),
        queryClient.invalidateQueries({
          queryKey: VEHICLE_ATTACHMENTS_QUERY_KEY,
        }),
      ]);
      toast.success(isEdit ? "Gasto actualizado" : "Gasto registrado");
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
          : isEdit
            ? "No se pudo actualizar el gasto."
            : "No se pudo registrar el gasto.",
      );
    }
  }

  const catalogStatus = useMemo((): "loading" | "success" | "error" => {
    if (categoriesQuery.isLoading || detailQuery.isLoading) {
      return "loading";
    }
    if (categoriesQuery.isError || detailQuery.isError) {
      return "error";
    }
    if (categoriesQuery.isSuccess && detailQuery.isSuccess) {
      return "success";
    }
    return "loading";
  }, [
    categoriesQuery.isError,
    categoriesQuery.isLoading,
    categoriesQuery.isSuccess,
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
    if (categoriesQuery.isError) {
      return categoriesQuery.error instanceof Error
        ? categoriesQuery.error.message
        : "No se pudieron cargar las categorías.";
    }
    return undefined;
  }, [
    categoriesQuery.error,
    categoriesQuery.isError,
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
    void categoriesQuery.refetch();
  }

  return (
    <ExpenseFormView
      vehicleLabel={vehicleLabel}
      mode={isEdit ? "edit" : "create"}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      categories={categoriesQuery.data ?? []}
      catalogStatus={catalogStatus}
      catalogErrorMessage={catalogErrorMessage}
      onRetryCatalog={onRetryCatalog}
      isSubmitting={isSubmitting || saveMutation.isPending}
      submitError={submitError}
      hasExistingAttachment={Boolean(initialExpense?.attachmentId)}
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      onCancel={onClose}
    />
  );
}
