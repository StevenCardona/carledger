"use client";

import { useState, type JSX } from "react";
import { useQuery } from "@tanstack/react-query";
import { PiggyBank } from "lucide-react";

import { getVehicleAnnualCost } from "@/features/vehicles/shared/api/get-vehicle-annual-cost";
import { VEHICLE_ANNUAL_COST_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import { MoneyText } from "@/shared/components/money-text";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formatCop } from "@/shared/lib/format-cop";

interface IVehicleAnnualCostCardProps {
  vehicleId: string;
}

/**
 * Resumen → Costo anual / reserva mensual (B-08 / web-ui-21).
 */
export function VehicleAnnualCostCard({
  vehicleId,
}: IVehicleAnnualCostCardProps): JSX.Element {
  const [detailOpen, setDetailOpen] = useState(false);

  const costQuery = useQuery({
    queryKey: [...VEHICLE_ANNUAL_COST_QUERY_KEY, vehicleId],
    queryFn: () => getVehicleAnnualCost(vehicleId),
    staleTime: 60_000,
  });

  if (costQuery.isLoading) {
    return <Skeleton className="h-28 w-full rounded-2xl" />;
  }

  if (costQuery.isError) {
    return (
      <QueryErrorState
        variant="card"
        title="No pudimos calcular la reserva"
        message={
          costQuery.error?.message ??
          "No se pudo cargar el costo anual."
        }
        onRetry={() => {
          void costQuery.refetch();
        }}
      />
    );
  }

  const data = costQuery.data;
  if (!data) {
    return (
      <section className="rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
        <p className="text-sm text-muted-foreground">
          Sin cálculo de costo anual todavía.
        </p>
      </section>
    );
  }

  const hasEstimate = data.annualEstimate > 0 || data.breakdown.length > 0;

  return (
    <section className="space-y-3 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <div className="flex items-start justify-between gap-3">
        <div>
          <p className="text-sm font-medium text-muted-foreground">
            Lo que debes reservar al mes
          </p>
          <p className="mt-2 text-[28px] leading-9 font-bold tracking-tight">
            {hasEstimate ? (
              <MoneyText
                amount={data.monthlyReserve}
                currency={data.currency}
              />
            ) : (
              "—"
            )}
          </p>
        </div>
        <span className="flex size-9 items-center justify-center rounded-xl bg-accent text-primary">
          <PiggyBank className="size-4" aria-hidden />
        </span>
      </div>

      {!hasEstimate ? (
        <p className="text-sm text-muted-foreground">
          Registra tanqueos, gastos o pendientes con valor estimado para ver
          la reserva sugerida.
        </p>
      ) : (
        <>
          <p className="text-sm text-muted-foreground">
            Estimado anual{" "}
            <span className="font-medium text-foreground">
              {formatCop(data.annualEstimate)}
            </span>
            . Estimado con tus propios registros.
          </p>
          <button
            type="button"
            className="text-sm font-semibold text-primary hover:underline"
            onClick={() => setDetailOpen((open) => !open)}
          >
            {detailOpen ? "Ocultar detalle" : "Ver detalle"}
          </button>
          {detailOpen ? (
            <ul className="space-y-2 border-t border-border/60 pt-3">
              {data.breakdown.length === 0 ? (
                <li className="text-sm text-muted-foreground">Sin datos</li>
              ) : (
                data.breakdown.map((item) => (
                  <li
                    key={item.code}
                    className="flex flex-wrap items-center justify-between gap-2 text-sm"
                  >
                    <span>{item.label || item.code}</span>
                    <span className="font-medium">
                      {formatCop(item.annual)}
                      <span className="ml-1 text-xs font-normal text-muted-foreground">
                        /año
                      </span>
                    </span>
                  </li>
                ))
              )}
            </ul>
          ) : null}
        </>
      )}
    </section>
  );
}
