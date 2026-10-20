"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { useRouter } from "next/navigation";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createVehicleExpense } from "@/features/vehicles/api/create-vehicle-expense";
import {
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_EXPENSES_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/constants/query-keys";
import { ExpenseFormView } from "@/features/vehicles/expense-form/expense-form.view";
import { useExpenseCategories } from "@/features/vehicles/expense-form/hooks/use-expense-categories";
import {
  emptyExpenseFormValues,
  expenseFormSchema,
  type ExpenseFormValues,
} from "@/features/vehicles/types/expense-form-schema";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { ApiRequestError } from "@/lib/api/api-agent";
import { APP_ROUTES } from "@/shared/layout/navigation";

interface IExpenseFormProps {
  vehicleId: string;
}

/**
 * Smart expense form: categories + POST /vehicles/{id}/expenses.
 */
export function ExpenseForm({ vehicleId }: IExpenseFormProps): JSX.Element {
  const router = useRouter();
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [hydrated, setHydrated] = useState(false);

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
    if (!detailQuery.data || hydrated) {
      return;
    }
    reset(emptyExpenseFormValues(detailQuery.data.currentOdometer));
    setHydrated(true);
  }, [detailQuery.data, hydrated, reset]);

  const saveMutation = useMutation({
    mutationFn: (values: ExpenseFormValues) => {
      const amount = Number(values.amount.replace(",", "."));
      const odometer = Number(values.odometer);
      const description = values.description?.trim();
      return createVehicleExpense(vehicleId, {
        categoryId: values.categoryId,
        amount,
        currency: "COP",
        date: values.date,
        odometer,
        description: description ? description : null,
      });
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
      ]);
      toast.success("Gasto registrado");
      router.push(`${APP_ROUTES.vehicles}/${vehicleId}`);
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
        error instanceof Error ? error.message : "No se pudo registrar el gasto.",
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
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      cancelHref={`${APP_ROUTES.vehicles}/${vehicleId}`}
    />
  );
}
