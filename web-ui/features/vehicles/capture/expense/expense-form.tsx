"use client";

import { useEffect, useMemo, useRef, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useForm } from "react-hook-form";
import { toast } from "sonner";

import { createProvider } from "@/features/providers/api/create-provider";
import { createVehicleExpense } from "@/features/vehicles/capture/expense/api/create-vehicle-expense";
import { createAttachment } from "@/features/vehicles/shared/api/create-attachment";
import { updateExpense } from "@/features/vehicles/shared/api/update-expense";
import { VEHICLE_ATTACHMENTS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import { invalidateVehicleQueries } from "@/features/vehicles/shared/lib/invalidate-vehicle-queries";
import { ExpenseFormView } from "@/features/vehicles/capture/expense/expense-form.view";
import { useExpenseConcepts } from "@/features/vehicles/capture/expense/hooks/use-expense-concepts";
import {
  emptyExpenseFormValues,
  expenseFormSchema,
  type ExpenseFormValues,
} from "@/features/vehicles/capture/expense/types/expense-form-schema";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";
import { useVehicleLabel } from "@/features/vehicles/shared/hooks/use-vehicle-label";
import { useVehicleDetail } from "@/features/vehicles/vehicle-detail/hooks/use-vehicle-detail";
import { useCurrentUser } from "@/features/onboarding/hooks/use-current-user";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IExpenseFormProps {
  vehicleId: string;
  onClose: () => void;
  initialExpense?: IVehicleExpenseApiItem | null;
}

/**
 * Smart expense form: create or update with conceptCode.
 */
export function ExpenseForm({
  vehicleId,
  onClose,
  initialExpense = null,
}: IExpenseFormProps): JSX.Element {
  const queryClient = useQueryClient();
  const [submitError, setSubmitError] = useState<string | null>(null);
  const [softWarning, setSoftWarning] = useState<string | null>(null);
  const skipSoftCheck = useRef(false);
  const [hydrated, setHydrated] = useState(false);
  const isEdit = Boolean(initialExpense);

  const detailQuery = useVehicleDetail(vehicleId, true);
  const conceptsQuery = useExpenseConcepts(true);
  const userQuery = useCurrentUser();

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
        conceptCode: initialExpense.conceptCode ?? "",
        amount: String(initialExpense.amount),
        date: initialExpense.date,
        odometer: String(initialExpense.odometer ?? ""),
        description: initialExpense.description ?? "",
        providerName: initialExpense.providerName ?? "",
        notes: "",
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
      const odometerRaw = values.odometer.trim();
      const odometer = odometerRaw ? Number(odometerRaw) : null;
      const description = values.description?.trim();
      let providerName = values.providerName?.trim() || null;
      if (providerName) {
        try {
          const provider = await createProvider({
            type: "workshop",
            name: providerName,
            cityId: userQuery.data?.cityId ?? null,
          });
          providerName = provider.name;
        } catch {
          // Keep typed name if provider catalog is unavailable.
        }
      }
      let attachmentId = initialExpense?.attachmentId ?? null;

      const fileList = values.receiptFile as FileList | undefined;
      const file = fileList?.[0];
      if (file) {
        const uploaded = await createAttachment(vehicleId, file, "invoice");
        attachmentId = uploaded.id;
      }

      const body = {
        conceptCode: values.conceptCode,
        amount,
        currency: "COP" as const,
        date: values.date,
        odometer,
        description: description ? description : null,
        providerName,
        attachmentId,
      };

      if (initialExpense) {
        return updateExpense(initialExpense.id, body);
      }
      return createVehicleExpense(vehicleId, body);
    },
  });

  async function persist(values: ExpenseFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await saveMutation.mutateAsync(values);
      await invalidateVehicleQueries(queryClient, [
        VEHICLE_ATTACHMENTS_QUERY_KEY,
      ]);
      toast.success(isEdit ? "Gasto actualizado" : "Gasto registrado");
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
        setSubmitError(
          "Corrige el kilometraje e intenta de nuevo.",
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

  async function onSubmit(values: ExpenseFormValues): Promise<void> {
    const amount = Number(values.amount.replace(",", "."));
    if (!skipSoftCheck.current && amount > 5_000_000) {
      setSoftWarning(
        "Este valor es mucho más alto de lo habitual. ¿Está bien?",
      );
      return;
    }
    skipSoftCheck.current = false;
    setSoftWarning(null);
    await persist(values);
  }

  const catalogStatus = useMemo((): "loading" | "success" | "error" => {
    if (conceptsQuery.isLoading || detailQuery.isLoading) {
      return "loading";
    }
    if (conceptsQuery.isError || detailQuery.isError) {
      return "error";
    }
    if (conceptsQuery.isSuccess && detailQuery.isSuccess) {
      return "success";
    }
    return "loading";
  }, [
    conceptsQuery.isError,
    conceptsQuery.isLoading,
    conceptsQuery.isSuccess,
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
    if (conceptsQuery.isError) {
      return conceptsQuery.error instanceof Error
        ? conceptsQuery.error.message
        : "No se pudieron cargar los conceptos.";
    }
    return undefined;
  }, [
    conceptsQuery.error,
    conceptsQuery.isError,
    detailQuery.error,
    detailQuery.isError,
  ]);

  const vehicleLabel = useVehicleLabel(detailQuery.data);

  function onRetryCatalog(): void {
    void detailQuery.refetch();
    void conceptsQuery.refetch();
  }

  return (
    <ExpenseFormView
      vehicleLabel={vehicleLabel}
      mode={isEdit ? "edit" : "create"}
      register={register}
      watch={watch}
      setValue={setValue}
      errors={errors}
      concepts={conceptsQuery.data ?? []}
      catalogStatus={catalogStatus}
      catalogErrorMessage={catalogErrorMessage}
      onRetryCatalog={onRetryCatalog}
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
      hasExistingAttachment={Boolean(initialExpense?.attachmentId)}
      providerCityId={userQuery.data?.cityId ?? null}
      onSubmit={() => {
        void handleSubmit(onSubmit)();
      }}
      onCancel={onClose}
    />
  );
}
