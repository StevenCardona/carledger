"use client";

import { useMemo, useState, type JSX } from "react";
import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { toast } from "sonner";

import { createFleet } from "@/features/fleets/api/create-fleet";
import { deleteFleet } from "@/features/fleets/api/delete-fleet";
import { listFleets } from "@/features/fleets/api/list-fleets";
import { useVehicles } from "@/features/vehicles/shared/hooks/use-vehicles";
import { PageHeader } from "@/shared/components/page-header";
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
import { ApiRequestError } from "@/lib/api/api-agent";

const FLEETS_QUERY_KEY = ["fleets"] as const;

/**
 * Fleets list + create / assign vehicles (B-02 / web-ui-17).
 */
export function FleetsScreen(): JSX.Element {
  const queryClient = useQueryClient();
  const fleetsQuery = useQuery({
    queryKey: FLEETS_QUERY_KEY,
    queryFn: listFleets,
  });
  const vehiclesQuery = useVehicles(true);

  const [dialogOpen, setDialogOpen] = useState(false);
  const [name, setName] = useState("");
  const [selectedIds, setSelectedIds] = useState<string[]>([]);

  const vehicles = vehiclesQuery.data ?? [];
  const fleets = fleetsQuery.data ?? [];

  const plateById = useMemo(() => {
    const map = new Map<string, string>();
    for (const vehicle of vehicles) {
      map.set(vehicle.id, `${vehicle.plate} · ${vehicle.displayName}`);
    }
    return map;
  }, [vehicles]);

  const createMutation = useMutation({
    mutationFn: async () => {
      return createFleet({
        name: name.trim(),
        vehicleIds: selectedIds,
      });
    },
    onSuccess: () => {
      toast.success("Flota creada");
      setDialogOpen(false);
      setName("");
      setSelectedIds([]);
      void queryClient.invalidateQueries({ queryKey: FLEETS_QUERY_KEY });
    },
    onError: (error) => {
      toast.error(
        error instanceof ApiRequestError
          ? error.message
          : "No se pudo crear la flota.",
      );
    },
  });

  const deleteMutation = useMutation({
    mutationFn: (fleetId: string) => deleteFleet(fleetId),
    onSuccess: () => {
      toast.success("Flota eliminada");
      void queryClient.invalidateQueries({ queryKey: FLEETS_QUERY_KEY });
    },
    onError: (error) => {
      toast.error(
        error instanceof ApiRequestError
          ? error.message
          : "No se pudo eliminar la flota.",
      );
    },
  });

  function toggleVehicle(id: string): void {
    setSelectedIds((current) =>
      current.includes(id)
        ? current.filter((item) => item !== id)
        : [...current, id],
    );
  }

  const loading = fleetsQuery.isLoading || vehiclesQuery.isLoading;
  const error = fleetsQuery.isError;

  return (
    <div className="space-y-6">
      <PageHeader
        title="Flotas"
        description="Agrupa vehículos para verlos juntos en el inicio."
        actions={
          <Button
            type="button"
            className="min-h-11"
            onClick={() => setDialogOpen(true)}
          >
            Agrupar en flota
          </Button>
        }
      />

      {loading ? (
        <div className="space-y-3">
          <Skeleton className="h-24 w-full rounded-2xl" />
          <Skeleton className="h-24 w-full rounded-2xl" />
        </div>
      ) : null}

      {error ? (
        <QueryErrorState
          variant="card"
          title="No pudimos cargar las flotas"
          message={
            fleetsQuery.error?.message ??
            "No se pudieron cargar las flotas."
          }
          onRetry={() => {
            void fleetsQuery.refetch();
          }}
        />
      ) : null}

      {!loading && !error && fleets.length === 0 ? (
        <div className="rounded-2xl bg-surface-card p-8 text-center shadow-sm ring-1 ring-border/60">
          <p className="text-base font-medium">Aún no tienes flotas</p>
          <p className="mt-2 text-sm text-muted-foreground">
            Crea una flota y elige qué vehículos incluir.
          </p>
          <Button
            type="button"
            className="mt-4 min-h-11"
            onClick={() => setDialogOpen(true)}
          >
            Agrupar en flota
          </Button>
        </div>
      ) : null}

      {!loading && !error && fleets.length > 0 ? (
        <ul className="grid gap-4 sm:grid-cols-2">
          {fleets.map((fleet) => (
            <li
              key={fleet.id}
              className="space-y-3 rounded-2xl bg-surface-card p-5 shadow-sm ring-1 ring-border/60"
            >
              <div className="flex items-start justify-between gap-3">
                <div>
                  <h2 className="text-base font-semibold">{fleet.name}</h2>
                  <p className="text-sm text-muted-foreground">
                    {fleet.vehicleIds.length === 1
                      ? "1 vehículo"
                      : `${fleet.vehicleIds.length} vehículos`}
                  </p>
                </div>
                <Button
                  type="button"
                  variant="ghost"
                  size="sm"
                  className="min-h-11 text-destructive"
                  disabled={deleteMutation.isPending}
                  onClick={() => deleteMutation.mutate(fleet.id)}
                >
                  Eliminar
                </Button>
              </div>
              {fleet.vehicleIds.length === 0 ? (
                <p className="text-sm text-muted-foreground">
                  Sin vehículos asignados.
                </p>
              ) : (
                <ul className="space-y-1 text-sm">
                  {fleet.vehicleIds.map((id) => (
                    <li key={id}>{plateById.get(id) ?? id}</li>
                  ))}
                </ul>
              )}
            </li>
          ))}
        </ul>
      ) : null}

      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent className="sm:max-w-md">
          <DialogHeader>
            <DialogTitle>Agrupar en flota</DialogTitle>
            <DialogDescription>
              Elige un nombre y los vehículos que pertenecen a la flota.
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-4 py-2">
            <div className="space-y-1.5">
              <label htmlFor="fleet-name" className="text-sm font-medium">
                Nombre
              </label>
              <input
                id="fleet-name"
                type="text"
                maxLength={80}
                className={formFieldClassName}
                value={name}
                onChange={(event) => setName(event.target.value)}
                placeholder="Ej. Flota trabajo"
              />
            </div>
            <div className="space-y-2">
              <p className="text-sm font-medium">Vehículos</p>
              {vehicles.length === 0 ? (
                <p className="text-sm text-muted-foreground">
                  No hay vehículos para agrupar.
                </p>
              ) : (
                <ul className="max-h-56 space-y-1 overflow-auto">
                  {vehicles.map((vehicle) => (
                    <label
                      key={vehicle.id}
                      className="flex min-h-11 cursor-pointer items-center gap-2 rounded-lg px-2 hover:bg-muted"
                    >
                      <input
                        type="checkbox"
                        checked={selectedIds.includes(vehicle.id)}
                        onChange={() => toggleVehicle(vehicle.id)}
                      />
                      <span className="text-sm">
                        {vehicle.plate} · {vehicle.displayName}
                      </span>
                    </label>
                  ))}
                </ul>
              )}
            </div>
          </div>
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              className="min-h-11"
              onClick={() => setDialogOpen(false)}
            >
              Cancelar
            </Button>
            <Button
              type="button"
              className="min-h-11"
              disabled={
                !name.trim() ||
                createMutation.isPending ||
                vehicles.length === 0
              }
              onClick={() => createMutation.mutate()}
            >
              {createMutation.isPending ? "Guardando…" : "Crear flota"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </div>
  );
}
