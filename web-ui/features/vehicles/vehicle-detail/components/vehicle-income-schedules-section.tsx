"use client";

import type { JSX } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { getVehicleIncomeSchedules } from "@/features/vehicles/shared/api/get-vehicle-income-schedules";
import { updateIncomeSchedule } from "@/features/vehicles/shared/api/update-income-schedule";
import { VEHICLE_INCOME_SCHEDULES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import {
  incomeScheduleFrequencyLabel,
  type IIncomeScheduleApiItem,
} from "@/features/vehicles/shared/types/income-schedule";
import { MoneyText } from "@/shared/components/money-text";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { StatusBadge } from "@/shared/components/status-badge";
import { Button } from "@/shared/components/ui/button";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formatIsoDateEsCO } from "@/shared/lib/format-es-co";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IVehicleIncomeSchedulesSectionProps {
  vehicleId: string;
}

/**
 * Ficha → Ingresos que se repiten (B-07 / web-ui-20).
 */
export function VehicleIncomeSchedulesSection({
  vehicleId,
}: IVehicleIncomeSchedulesSectionProps): JSX.Element {
  const queryClient = useQueryClient();

  const schedulesQuery = useQuery({
    queryKey: [...VEHICLE_INCOME_SCHEDULES_QUERY_KEY, vehicleId],
    queryFn: () => getVehicleIncomeSchedules(vehicleId),
  });

  const stopMutation = useMutation({
    mutationFn: (schedule: IIncomeScheduleApiItem) =>
      updateIncomeSchedule(schedule.id, {
        amount: schedule.amount,
        currency: schedule.currency,
        description: schedule.description,
        frequency: schedule.frequency,
        includeSundays: schedule.includeSundays,
        startsOn: schedule.startsOn,
        endsOn: schedule.endsOn,
        status: "stopped",
      }),
    onSuccess: () => {
      toast.success("Ingreso repetido detenido.");
      void queryClient.invalidateQueries({
        queryKey: VEHICLE_INCOME_SCHEDULES_QUERY_KEY,
      });
    },
    onError: (error) => {
      const message =
        error instanceof ApiRequestError
          ? error.message
          : "No se pudo detener el ingreso.";
      toast.error(message);
    },
  });

  const schedules = schedulesQuery.data ?? [];

  return (
    <section className="space-y-4 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <h2 className="text-base font-semibold">Ingresos que se repiten</h2>
      <p className="text-sm text-muted-foreground">
        Actívalos con el interruptor «Se repite» al registrar un ingreso.
      </p>

      {schedulesQuery.isLoading ? (
        <div className="space-y-2">
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {schedulesQuery.isError ? (
        <QueryErrorState
          variant="card"
          title="No pudimos cargar los ingresos repetidos"
          message={
            schedulesQuery.error?.message ??
            "No se pudo cargar las programaciones."
          }
          onRetry={() => {
            void schedulesQuery.refetch();
          }}
        />
      ) : null}

      {schedulesQuery.isSuccess && schedules.length === 0 ? (
        <p className="text-sm text-muted-foreground">
          No hay programaciones de ingreso.
        </p>
      ) : null}

      {schedulesQuery.isSuccess && schedules.length > 0 ? (
        <ul className="divide-y divide-border/60">
          {schedules.map((schedule) => {
            const isActive = schedule.status === "active";
            return (
              <li
                key={schedule.id}
                className="flex flex-wrap items-center justify-between gap-2 py-3"
              >
                <div className="min-w-0 space-y-1">
                  <p className="text-sm font-medium">
                    <MoneyText
                      amount={schedule.amount}
                      currency={schedule.currency}
                      className="inline text-sm"
                    />
                    {schedule.description
                      ? ` · ${schedule.description}`
                      : ""}
                  </p>
                  <p className="text-xs text-muted-foreground">
                    {incomeScheduleFrequencyLabel(schedule.frequency)} · desde{" "}
                    {formatIsoDateEsCO(schedule.startsOn)}
                    {schedule.endsOn
                      ? ` · hasta ${formatIsoDateEsCO(schedule.endsOn)}`
                      : ""}
                  </p>
                </div>
                <div className="flex items-center gap-2">
                  <StatusBadge tone={isActive ? "success" : "muted"}>
                    {isActive ? "Activo" : "Detenido"}
                  </StatusBadge>
                  {isActive ? (
                    <Button
                      type="button"
                      variant="ghost"
                      size="sm"
                      className="min-h-11 text-destructive"
                      disabled={stopMutation.isPending}
                      onClick={() => {
                        if (
                          window.confirm(
                            "¿Detener este ingreso repetido? Ya no se generarán nuevos ingresos.",
                          )
                        ) {
                          stopMutation.mutate(schedule);
                        }
                      }}
                    >
                      Detener
                    </Button>
                  ) : null}
                </div>
              </li>
            );
          })}
        </ul>
      ) : null}
    </section>
  );
}
