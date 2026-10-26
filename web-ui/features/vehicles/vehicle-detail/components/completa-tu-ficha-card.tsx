"use client";

import { useMemo, useState, type JSX } from "react";
import Link from "next/link";
import { useMutation, useQueryClient } from "@tanstack/react-query";
import { Camera, Droplets, Palette, Shield } from "lucide-react";
import { toast } from "sonner";

import { dismissProfileCard } from "@/features/vehicles/vehicle-detail/api/dismiss-profile-card";
import { createPendingItem } from "@/features/vehicles/shared/api/create-pending-item";
import {
  UPCOMING_PENDING_ITEMS_QUERY_KEY,
  VEHICLE_DETAIL_QUERY_KEY,
  VEHICLE_PENDING_ITEMS_QUERY_KEY,
} from "@/features/vehicles/shared/constants/query-keys";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import { Button } from "@/shared/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/shared/components/ui/dialog";
import { FieldLabel } from "@/shared/components/field-label";
import { formFieldClassName } from "@/shared/lib/form-field-class";
import { todayColombiaIsoDate } from "@/features/vehicles/shared/lib/colombia-period";
import { APP_ROUTES } from "@/shared/layout/navigation";

export interface ICompletaTuFichaCardProps {
  vehicleId: string;
  profileCardDismissedAt: string | null;
  photoUrl: string | null;
  color: string | null | undefined;
  fuelType: string | null | undefined;
  pendingItems: readonly IPendingItemApiItem[];
  editHref: string;
}

type ProfileCardItemId =
  | "photo"
  | "color"
  | "fuel"
  | "soat"
  | "tecnomecanica";

interface IProfileCardItem {
  id: ProfileCardItemId;
  label: string;
  done: boolean;
  href?: string;
  action?: "due-date";
}

/**
 * UX-08 post-create checklist: Foto, Color, Combustible, SOAT, tecnomecánica.
 */
export function CompletaTuFichaCard({
  vehicleId,
  profileCardDismissedAt,
  photoUrl,
  color,
  fuelType,
  pendingItems,
  editHref,
}: ICompletaTuFichaCardProps): JSX.Element | null {
  const queryClient = useQueryClient();
  const [dueDialog, setDueDialog] = useState<"soat" | "tecnomecanica" | null>(
    null,
  );
  const [dueDate, setDueDate] = useState(todayColombiaIsoDate());

  const hasSoat = pendingItems.some(
    (item) =>
      item.conceptCode === "soat" &&
      item.status !== "completed" &&
      item.status !== "cancelled",
  );
  const hasTecno = pendingItems.some(
    (item) =>
      item.conceptCode === "tecnomecanica" &&
      item.status !== "completed" &&
      item.status !== "cancelled",
  );

  const items = useMemo((): IProfileCardItem[] => {
    return [
      {
        id: "photo",
        label: "Foto",
        done: Boolean(photoUrl),
        href: editHref,
      },
      {
        id: "color",
        label: "Color",
        done: Boolean(color?.trim()),
        href: editHref,
      },
      {
        id: "fuel",
        label: "Combustible",
        done: Boolean(fuelType?.trim()),
        href: editHref,
      },
      {
        id: "soat",
        label: "¿Cuándo vence el SOAT?",
        done: hasSoat,
        action: "due-date",
      },
      {
        id: "tecnomecanica",
        label: "¿Y la tecnomecánica?",
        done: hasTecno,
        action: "due-date",
      },
    ];
  }, [photoUrl, color, fuelType, hasSoat, hasTecno, editHref]);

  const openItems = items.filter((item) => !item.done);

  const dismissMutation = useMutation({
    mutationFn: () => dismissProfileCard(vehicleId),
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: VEHICLE_DETAIL_QUERY_KEY });
      toast.success("Puedes completar la ficha cuando quieras");
    },
    onError: (error) => {
      toast.error(
        error instanceof Error ? error.message : "No se pudo ocultar la tarjeta.",
      );
    },
  });

  const createDueMutation = useMutation({
    mutationFn: async (conceptCode: "soat" | "tecnomecanica") => {
      return createPendingItem(vehicleId, {
        conceptCode,
        dueDate,
        repeatEveryMonths: 12,
      });
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({
        queryKey: VEHICLE_PENDING_ITEMS_QUERY_KEY,
      });
      await queryClient.invalidateQueries({
        queryKey: UPCOMING_PENDING_ITEMS_QUERY_KEY,
      });
      setDueDialog(null);
      toast.success("Pendiente creado");
    },
    onError: (error) => {
      toast.error(
        error instanceof Error ? error.message : "No se pudo crear el pendiente.",
      );
    },
  });

  if (profileCardDismissedAt || openItems.length === 0) {
    return null;
  }

  return (
    <>
      <section
        className="rounded-2xl border border-primary/25 bg-primary/5 p-4 shadow-sm"
        aria-labelledby="completa-ficha-title"
      >
        <div className="flex flex-wrap items-start justify-between gap-3">
          <div>
            <h2
              id="completa-ficha-title"
              className="text-base font-semibold text-foreground"
            >
              Completa tu ficha
            </h2>
            <p className="mt-0.5 text-sm text-muted-foreground">
              Unos datos más y tendrás mejor control de vencimientos y costos.
            </p>
          </div>
          <Button
            type="button"
            variant="ghost"
            size="sm"
            disabled={dismissMutation.isPending}
            onClick={() => dismissMutation.mutate()}
          >
            Ahora no
          </Button>
        </div>
        <ul className="mt-4 space-y-2">
          {openItems.map((item) => {
            const Icon =
              item.id === "photo"
                ? Camera
                : item.id === "color"
                  ? Palette
                  : item.id === "fuel"
                    ? Droplets
                    : Shield;
            const content = (
              <span className="flex min-h-11 items-center gap-3 rounded-xl border border-border bg-card px-3 py-2 text-sm font-medium text-foreground transition-colors hover:border-primary/40">
                <Icon className="size-4 shrink-0 text-primary" aria-hidden />
                {item.label}
              </span>
            );
            if (item.href) {
              return (
                <li key={item.id}>
                  <Link href={item.href}>{content}</Link>
                </li>
              );
            }
            return (
              <li key={item.id}>
                <button
                  type="button"
                  className="w-full text-left"
                  onClick={() => {
                    setDueDate(todayColombiaIsoDate());
                    setDueDialog(
                      item.id === "soat" ? "soat" : "tecnomecanica",
                    );
                  }}
                >
                  {content}
                </button>
              </li>
            );
          })}
        </ul>
        <p className="mt-3 text-xs text-muted-foreground">
          También puedes editar todo en{" "}
          <Link
            href={`${APP_ROUTES.vehicles}/${vehicleId}/edit`}
            className="font-medium text-primary hover:underline"
          >
            Editar vehículo
          </Link>
          .
        </p>
      </section>

      <Dialog
        open={dueDialog !== null}
        onOpenChange={(open) => {
          if (!open) {
            setDueDialog(null);
          }
        }}
      >
        <DialogContent>
          <DialogHeader>
            <DialogTitle>
              {dueDialog === "soat"
                ? "Vencimiento del SOAT"
                : "Vencimiento de la tecnomecánica"}
            </DialogTitle>
            <DialogDescription>
              Creamos un pendiente con repetición cada 12 meses.
            </DialogDescription>
          </DialogHeader>
          <div className="space-y-1.5">
            <FieldLabel htmlFor="profile-card-due">Fecha de vencimiento</FieldLabel>
            <input
              id="profile-card-due"
              type="date"
              className={formFieldClassName}
              value={dueDate}
              onChange={(event) => setDueDate(event.target.value)}
            />
          </div>
          <DialogFooter>
            <Button
              type="button"
              variant="outline"
              onClick={() => setDueDialog(null)}
            >
              Cancelar
            </Button>
            <Button
              type="button"
              disabled={!dueDate || createDueMutation.isPending}
              onClick={() => {
                if (dueDialog) {
                  createDueMutation.mutate(dueDialog);
                }
              }}
            >
              {createDueMutation.isPending ? "Guardando…" : "Guardar"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>
    </>
  );
}
