"use client";

import { useMemo, type JSX } from "react";
import { useQuery } from "@tanstack/react-query";

import { getReferenceRules } from "@/features/vehicles/shared/api/get-reference-rules";
import { getVehiclePendingItems } from "@/features/vehicles/shared/api/get-vehicle-pending-items";
import { resolvePicoYPlacaCirculation } from "@/features/vehicles/shared/lib/pico-y-placa";
import { StatusBadge } from "@/shared/components/status-badge";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formatIsoDateEsCO } from "@/shared/lib/format-es-co";
import { conceptCodeLabel } from "@/shared/lib/glossary-labels";

interface IRegulatoryStatusSectionProps {
  vehicleId: string;
  plate: string;
  registrationCityId: string | null;
  vehicleClassId?: string | null;
}

/**
 * Ficha → Estado reglamentario (F1-06): pico y placa + vencimientos SOAT/tecno.
 */
export function RegulatoryStatusSection({
  vehicleId,
  plate,
  registrationCityId,
  vehicleClassId,
}: IRegulatoryStatusSectionProps): JSX.Element {
  const rulesQuery = useQuery({
    queryKey: [
      "reference-rules",
      "pico_y_placa",
      registrationCityId,
      vehicleClassId,
    ],
    queryFn: () =>
      getReferenceRules({
        type: "pico_y_placa",
        cityId: registrationCityId,
        vehicleClassId: vehicleClassId ?? undefined,
      }),
    enabled: Boolean(registrationCityId),
    staleTime: 5 * 60_000,
  });

  const pendingQuery = useQuery({
    queryKey: ["vehicle-pending-items", vehicleId, "regulatory"],
    queryFn: () => getVehiclePendingItems(vehicleId, "pending"),
    staleTime: 60_000,
  });

  const circulation = useMemo(() => {
    const rules = rulesQuery.data ?? [];
    if (!registrationCityId || rules.length === 0) {
      return null;
    }
    const rule =
      rules.find(
        (item) =>
          !vehicleClassId ||
          !item.vehicleClassId ||
          item.vehicleClassId === vehicleClassId,
      ) ?? rules[0];
    if (!rule) {
      return null;
    }
    return resolvePicoYPlacaCirculation(plate, rule.params);
  }, [plate, registrationCityId, rulesQuery.data, vehicleClassId]);

  const docPendings = useMemo(() => {
    const items = pendingQuery.data ?? [];
    return items.filter(
      (item) =>
        item.conceptCode === "soat" || item.conceptCode === "tecnomecanica",
    );
  }, [pendingQuery.data]);

  const loading = rulesQuery.isLoading || pendingQuery.isLoading;

  return (
    <section className="space-y-4 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <h2 className="text-base font-semibold">Estado reglamentario</h2>

      {loading ? (
        <div className="space-y-2">
          <Skeleton className="h-8 w-36" />
          <Skeleton className="h-5 w-48" />
        </div>
      ) : (
        <div className="space-y-3">
          {circulation?.label ? (
            <StatusBadge
              tone={
                circulation.kind === "restricted" ? "destructive" : "success"
              }
              className="rounded-lg px-3 py-1.5 text-sm font-medium"
            >
              Pico y placa · {circulation.label}
            </StatusBadge>
          ) : null}

          {docPendings.length === 0 ? (
            <p className="text-sm text-muted-foreground">
              Sin vencimientos de SOAT o tecnomecánica en pendientes.
            </p>
          ) : (
            <ul className="space-y-2">
              {docPendings.map((item) => (
                <li
                  key={item.id}
                  className="flex flex-wrap items-center justify-between gap-2 text-sm"
                >
                  <span className="font-medium">
                    {item.displayTitle ||
                      item.title?.trim() ||
                      conceptCodeLabel(item.conceptCode) ||
                      item.conceptCode}
                  </span>
                  <span className="text-muted-foreground">
                    {item.dueDate
                      ? `Vence ${formatIsoDateEsCO(item.dueDate)}`
                      : item.dueOdometerKm != null
                        ? `A los ${item.dueOdometerKm.toLocaleString("es-CO")} km`
                        : "Sin fecha"}
                  </span>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
    </section>
  );
}
