"use client";

import { useState, type JSX } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { createVehicleEvent } from "@/features/vehicles/shared/api/create-vehicle-event";
import { getVehicleEvents } from "@/features/vehicles/shared/api/get-vehicle-events";
import { VEHICLE_EVENTS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import {
  VEHICLE_EVENT_TYPE_OPTIONS,
  vehicleEventTypeLabel,
} from "@/features/vehicles/shared/types/vehicle-event";
import { FieldLabel } from "@/shared/components/field-label";
import { QueryErrorState } from "@/shared/components/query-error-state";
import { Button } from "@/shared/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { Skeleton } from "@/shared/components/ui/skeleton";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { formatIsoDateEsCO, formatKm } from "@/shared/lib/format-es-co";
import { ApiRequestError } from "@/lib/api/api-agent";

interface IVehicleEventsSectionProps {
  vehicleId: string;
}

/**
 * Ficha → Eventos importantes (B-06 / web-ui-19).
 */
export function VehicleEventsSection({
  vehicleId,
}: IVehicleEventsSectionProps): JSX.Element {
  const queryClient = useQueryClient();
  const [createOpen, setCreateOpen] = useState(false);
  const [type, setType] = useState("other");
  const [eventDate, setEventDate] = useState(todayColombiaIsoDate());
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [odometerKm, setOdometerKm] = useState("");
  const [formError, setFormError] = useState<string | null>(null);

  const eventsQuery = useQuery({
    queryKey: [...VEHICLE_EVENTS_QUERY_KEY, vehicleId],
    queryFn: () => getVehicleEvents(vehicleId),
  });

  const createMutation = useMutation({
    mutationFn: () => {
      const trimmedTitle = title.trim();
      if (!trimmedTitle) {
        throw new Error("Escribe un título para el evento.");
      }
      if (!eventDate) {
        throw new Error("Indica la fecha del evento.");
      }
      const odo = odometerKm.trim()
        ? Number(odometerKm.replace(",", "."))
        : null;
      return createVehicleEvent(vehicleId, {
        type,
        eventDate,
        title: trimmedTitle,
        description: description.trim() || null,
        odometerKm: odo != null && Number.isFinite(odo) ? odo : null,
      });
    },
    onSuccess: () => {
      toast.success("Evento registrado.");
      setCreateOpen(false);
      resetForm();
      void queryClient.invalidateQueries({
        queryKey: VEHICLE_EVENTS_QUERY_KEY,
      });
    },
    onError: (error) => {
      const message =
        error instanceof ApiRequestError || error instanceof Error
          ? error.message
          : "No se pudo registrar el evento.";
      setFormError(message);
      toast.error(message);
    },
  });

  function resetForm(): void {
    setType("other");
    setEventDate(todayColombiaIsoDate());
    setTitle("");
    setDescription("");
    setOdometerKm("");
    setFormError(null);
  }

  const events = eventsQuery.data ?? [];

  return (
    <section className="space-y-4 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60">
      <div className="flex flex-wrap items-center justify-between gap-3">
        <h2 className="text-base font-semibold">Eventos importantes</h2>
        <Button
          type="button"
          size="sm"
          className="min-h-11"
          onClick={() => {
            resetForm();
            setCreateOpen(true);
          }}
        >
          Agregar evento
        </Button>
      </div>

      {eventsQuery.isLoading ? (
        <div className="space-y-2">
          <Skeleton className="h-10 w-full" />
          <Skeleton className="h-10 w-full" />
        </div>
      ) : null}

      {eventsQuery.isError ? (
        <QueryErrorState
          variant="card"
          title="No pudimos cargar los eventos"
          message={
            eventsQuery.error?.message ??
            "No se pudo cargar la historia del vehículo."
          }
          onRetry={() => {
            void eventsQuery.refetch();
          }}
        />
      ) : null}

      {eventsQuery.isSuccess && events.length === 0 ? (
        <p className="text-sm text-muted-foreground">
          Sin eventos de historia. Registra choques, modificaciones y otros
          hitos para la ficha del vehículo.
        </p>
      ) : null}

      {eventsQuery.isSuccess && events.length > 0 ? (
        <ul className="divide-y divide-border/60">
          {events.map((event) => (
            <li key={event.id} className="space-y-1 py-3">
              <div className="flex flex-wrap items-baseline justify-between gap-2">
                <p className="text-sm font-medium">{event.title}</p>
                <span className="text-xs text-muted-foreground">
                  {formatIsoDateEsCO(event.eventDate)}
                </span>
              </div>
              <p className="text-xs text-muted-foreground">
                {vehicleEventTypeLabel(event.type)}
                {event.odometerKm != null
                  ? ` · ${formatKm(event.odometerKm)}`
                  : ""}
              </p>
              {event.description ? (
                <p className="text-sm text-muted-foreground">
                  {event.description}
                </p>
              ) : null}
            </li>
          ))}
        </ul>
      ) : null}

      <Dialog
        open={createOpen}
        onOpenChange={(open) => {
          setCreateOpen(open);
          if (!open) {
            resetForm();
          }
        }}
      >
        <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Agregar evento</DialogTitle>
            <DialogDescription>
              Documenta un hito importante en la historia del vehículo.
            </DialogDescription>
          </DialogHeader>

          <div className="space-y-3 py-2">
            <div className="space-y-1.5">
              <FieldLabel htmlFor="event-type" required>
                Tipo
              </FieldLabel>
              <select
                id="event-type"
                className={formFieldClassName}
                value={type}
                onChange={(event) => setType(event.target.value)}
                disabled={createMutation.isPending}
              >
                {VEHICLE_EVENT_TYPE_OPTIONS.map((option) => (
                  <option key={option.id} value={option.id}>
                    {option.label}
                  </option>
                ))}
              </select>
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="event-title" required>
                Título
              </FieldLabel>
              <input
                id="event-title"
                type="text"
                maxLength={200}
                className={formFieldClassName}
                value={title}
                onChange={(event) => setTitle(event.target.value)}
                disabled={createMutation.isPending}
              />
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="event-date" required>
                Fecha
              </FieldLabel>
              <input
                id="event-date"
                type="date"
                className={formFieldClassName}
                value={eventDate}
                onChange={(event) => setEventDate(event.target.value)}
                disabled={createMutation.isPending}
              />
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="event-description">Descripción</FieldLabel>
              <textarea
                id="event-description"
                rows={3}
                maxLength={2000}
                className={formFieldClassName}
                value={description}
                onChange={(event) => setDescription(event.target.value)}
                disabled={createMutation.isPending}
              />
            </div>

            <div className="space-y-1.5">
              <FieldLabel htmlFor="event-odometer">Kilometraje</FieldLabel>
              <input
                id="event-odometer"
                type="number"
                inputMode="numeric"
                min={0}
                className={formFieldClassName}
                value={odometerKm}
                onChange={(event) => setOdometerKm(event.target.value)}
                disabled={createMutation.isPending}
              />
            </div>

            {formError ? (
              <p className="text-sm text-destructive" role="alert">
                {formError}
              </p>
            ) : null}
          </div>

          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              disabled={createMutation.isPending}
              onClick={() => setCreateOpen(false)}
            >
              Cancelar
            </Button>
            <Button
              type="button"
              disabled={createMutation.isPending}
              onClick={() => {
                setFormError(null);
                createMutation.mutate();
              }}
            >
              {createMutation.isPending ? "Guardando…" : "Guardar evento"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </section>
  );
}
