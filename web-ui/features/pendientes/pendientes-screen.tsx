"use client";

import { useEffect, useMemo, useState, type JSX } from "react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { useQueryState, parseAsString } from "nuqs";
import { useForm } from "react-hook-form";
import { toast } from "sonner";
import { Plus } from "lucide-react";

import { CompletePendingDialog } from "@/features/pendientes/components/complete-pending-dialog";
import { PendingFormView } from "@/features/pendientes/components/pending-form.view";
import { useUpcomingPendingItems } from "@/features/pendientes/hooks/use-upcoming-pending-items";
import {
  emptyPendingFormValues,
  pendingFormSchema,
  type PendingFormValues,
} from "@/features/pendientes/types/pending-form-schema";
import { completePendingItem } from "@/features/vehicles/shared/api/complete-pending-item";
import { createPendingItem } from "@/features/vehicles/shared/api/create-pending-item";
import {
  DASHBOARD_QUERY_KEY,
  UPCOMING_PENDING_ITEMS_QUERY_KEY,
  VEHICLE_PENDING_ITEMS_QUERY_KEY,
  VEHICLES_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import { useVehicles } from "@/features/vehicles/shared/hooks/use-vehicles";
import { mapPendingItemToRow } from "@/features/vehicles/shared/lib/map-pending-item";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import {
  PendientesCard,
  type IPendienteRow,
} from "@/shared/components/pendientes-card";
import { FormDialog } from "@/shared/components/form-dialog";
import { PageHeader } from "@/shared/components/page-header";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { SearchableSelect } from "@/shared/components/searchable-select";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { APP_ROUTES } from "@/shared/layout/navigation";

interface IPendientesScreenProps {
  /** When set, locks the list to one vehicle (detail tab). */
  lockedVehicleId?: string;
}

/**
 * Pendientes list + create + complete (UX-05/06).
 */
export function PendientesScreen({
  lockedVehicleId,
}: IPendientesScreenProps = {}): JSX.Element {
  const queryClient = useQueryClient();
  const [vehicleFilter, setVehicleFilter] = useQueryState(
    "vehicleId",
    parseAsString.withDefault(""),
  );
  const [addOpen, setAddOpen] = useState(false);
  const [completeTarget, setCompleteTarget] =
    useState<IPendingItemApiItem | null>(null);
  const [submitError, setSubmitError] = useState<string | null>(null);

  const vehiclesQuery = useVehicles(true);
  const vehicles = vehiclesQuery.data ?? [];

  const scopeVehicleId = lockedVehicleId || vehicleFilter || null;

  const upcomingQuery = useUpcomingPendingItems(
    scopeVehicleId,
    50,
    true,
  );

  const {
    register,
    handleSubmit,
    reset,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<PendingFormValues>({
    resolver: zodResolver(pendingFormSchema),
    defaultValues: emptyPendingFormValues(lockedVehicleId ?? ""),
  });

  useEffect(() => {
    if (lockedVehicleId) {
      setValue("vehicleId", lockedVehicleId);
    }
  }, [lockedVehicleId, setValue]);

  const createMutation = useMutation({
    mutationFn: (values: PendingFormValues) => {
      const estimated = values.estimatedAmount.trim();
      const dueKm = values.dueOdometerKm.trim();
      const repeatMonths = values.repeatEveryMonths?.trim();
      const repeatKm = values.repeatEveryKm?.trim();
      return createPendingItem(values.vehicleId, {
        conceptCode: values.conceptCode,
        title: values.title?.trim() || null,
        dueDate: values.dueDate.trim() || null,
        dueOdometerKm: dueKm ? Number(dueKm) : null,
        estimatedAmount: estimated
          ? Number(estimated.replace(",", "."))
          : null,
        repeatEveryMonths: repeatMonths ? Number(repeatMonths) : null,
        repeatEveryKm: repeatKm ? Number(repeatKm) : null,
        notifyDaysBefore: Number(values.notifyDaysBefore || 30),
        notifyKmBefore: Number(values.notifyKmBefore || 500),
      });
    },
  });

  const completeMutation = useMutation({
    mutationFn: (args: {
      id: string;
      amount: number | null;
      date: string;
      odometerKm: number | null;
    }) =>
      completePendingItem(args.id, {
        amount: args.amount,
        date: args.date,
        odometerKm: args.odometerKm,
      }),
  });

  async function invalidatePending(): Promise<void> {
    await Promise.all([
      queryClient.invalidateQueries({
        queryKey: UPCOMING_PENDING_ITEMS_QUERY_KEY,
      }),
      queryClient.invalidateQueries({
        queryKey: VEHICLE_PENDING_ITEMS_QUERY_KEY,
      }),
      queryClient.invalidateQueries({ queryKey: VEHICLES_QUERY_KEY }),
      queryClient.invalidateQueries({ queryKey: DASHBOARD_QUERY_KEY }),
    ]);
  }

  async function onCreate(values: PendingFormValues): Promise<void> {
    setSubmitError(null);
    try {
      await createMutation.mutateAsync(values);
      await invalidatePending();
      toast.success("Pendiente agregado");
      setAddOpen(false);
      reset(emptyPendingFormValues(lockedVehicleId ?? values.vehicleId));
    } catch (error) {
      setSubmitError(
        error instanceof Error
          ? error.message
          : "No se pudo guardar el pendiente.",
      );
    }
  }

  async function onComplete(args: {
    amount: number | null;
    date: string;
    odometerKm: number | null;
  }): Promise<void> {
    if (!completeTarget) {
      return;
    }
    try {
      await completeMutation.mutateAsync({
        id: completeTarget.id,
        ...args,
      });
      await invalidatePending();
      toast.success("Pendiente marcado como hecho");
      setCompleteTarget(null);
    } catch (error) {
      toast.error(
        error instanceof Error
          ? error.message
          : "No se pudo completar el pendiente.",
      );
    }
  }

  const rows: readonly IPendienteRow[] = useMemo(() => {
    return (upcomingQuery.data ?? []).map((item) => {
      const mapped = mapPendingItemToRow(item);
      return {
        id: mapped.id,
        title: mapped.title,
        vehicleLabel: lockedVehicleId ? undefined : mapped.vehicleLabel,
        dueLabel: mapped.dueLabel,
        statusLabel: mapped.statusLabel,
        urgency: mapped.urgency,
      };
    });
  }, [lockedVehicleId, upcomingQuery.data]);

  const currentOdometer = useMemo(() => {
    if (!completeTarget) {
      return 0;
    }
    const vehicle = vehicles.find((item) => item.id === completeTarget.vehicleId);
    return vehicle?.currentOdometer ?? 0;
  }, [completeTarget, vehicles]);

  const isLoading = vehiclesQuery.isLoading || upcomingQuery.isLoading;
  const isError = vehiclesQuery.isError || upcomingQuery.isError;

  if (isLoading) {
    return (
      <div className="mx-auto w-full max-w-3xl space-y-4">
        {!lockedVehicleId ? (
          <PageHeader title="Pendientes" description="Lo que viene en tus vehículos." />
        ) : null}
        <Skeleton className="h-48 rounded-2xl" />
      </div>
    );
  }

  if (isError) {
    return (
      <div className="mx-auto w-full max-w-3xl space-y-4">
        {!lockedVehicleId ? <PageHeader title="Pendientes" /> : null}
        <QueryErrorState
          title="No pudimos cargar los pendientes"
          message="Revisa tu conexión e inténtalo de nuevo."
          onRetry={() => {
            void vehiclesQuery.refetch();
            void upcomingQuery.refetch();
          }}
        />
      </div>
    );
  }

  return (
    <div className="mx-auto w-full max-w-3xl space-y-6">
      {!lockedVehicleId ? (
        <PageHeader
          title="Pendientes"
          description="Documentos y mantenimientos por hacer."
          actions={
            <Button
              type="button"
              className="min-h-11 gap-1.5"
              onClick={() => {
                reset(
                  emptyPendingFormValues(
                    vehicleFilter || vehicles[0]?.id || "",
                  ),
                );
                setAddOpen(true);
              }}
            >
              <Plus className="size-4" aria-hidden />
              Agregar pendiente
            </Button>
          }
        />
      ) : (
        <div className="flex justify-end">
          <Button
            type="button"
            className="min-h-11 gap-1.5"
            onClick={() => {
              reset(emptyPendingFormValues(lockedVehicleId));
              setAddOpen(true);
            }}
          >
            <Plus className="size-4" aria-hidden />
            Agregar pendiente
          </Button>
        </div>
      )}

      {!lockedVehicleId && vehicles.length > 1 ? (
        <label className="flex max-w-sm flex-col gap-1 text-sm text-muted-foreground">
          <span>Vehículo</span>
          <SearchableSelect
            options={[
              { id: "", label: "Todos mis vehículos" },
              ...vehicles.map((vehicle) => ({
                id: vehicle.id,
                label: `${vehicle.displayName} · ${vehicle.plate}`,
              })),
            ]}
            value={vehicleFilter}
            onChange={(next) => {
              void setVehicleFilter(next || null);
            }}
            placeholder="Todos mis vehículos"
          />
        </label>
      ) : null}

      <PendientesCard
        title={lockedVehicleId ? "Pendientes" : "Lo que viene"}
        items={rows}
        emptyLabel="No tienes pendientes. Agrega el vencimiento de tu SOAT."
        showComplete
        onComplete={(id) => {
          const item = (upcomingQuery.data ?? []).find((row) => row.id === id);
          if (item) {
            setCompleteTarget(item);
          }
        }}
        footer={
          rows.length === 0 ? (
            <Button
              type="button"
              variant="outline"
              className="min-h-11"
              onClick={() => {
                reset(
                  emptyPendingFormValues(
                    lockedVehicleId || vehicleFilter || vehicles[0]?.id || "",
                  ),
                );
                setAddOpen(true);
              }}
            >
              Agregar pendiente
            </Button>
          ) : null
        }
      />

      <FormDialog open={addOpen} onOpenChange={setAddOpen}>
        <div className="space-y-1 pb-2">
          <h2 className="text-lg font-semibold text-foreground">
            Agregar pendiente
          </h2>
          <p className="text-sm text-muted-foreground">
            Programa un documento o mantenimiento.
          </p>
        </div>
        <PendingFormView
          register={register}
          watch={watch}
          setValue={setValue}
          errors={errors}
          vehicles={vehicles}
          hideVehicleSelect={Boolean(lockedVehicleId)}
          isSubmitting={isSubmitting || createMutation.isPending}
          submitError={submitError}
          onSubmit={() => {
            void handleSubmit(onCreate)();
          }}
          onCancel={() => setAddOpen(false)}
        />
      </FormDialog>

      <CompletePendingDialog
        open={Boolean(completeTarget)}
        title={completeTarget?.displayTitle ?? ""}
        estimatedAmount={completeTarget?.estimatedAmount ?? null}
        currentOdometer={currentOdometer}
        isSubmitting={completeMutation.isPending}
        onOpenChange={(open) => {
          if (!open) {
            setCompleteTarget(null);
          }
        }}
        onSave={(values) => {
          void onComplete(values);
        }}
        onSkipAmount={(values) => {
          void onComplete({ amount: null, ...values });
        }}
      />

      {!lockedVehicleId && vehicles.length === 0 ? (
        <p className="text-sm text-muted-foreground">
          Primero{" "}
          <a href={APP_ROUTES.vehicleNew} className="font-medium text-primary">
            agrega un vehículo
          </a>
          .
        </p>
      ) : null}
    </div>
  );
}
