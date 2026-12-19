import type { JSX } from "react";
import Link from "next/link";
import { Gauge } from "lucide-react";

import { formatNextPendingChip } from "@/features/vehicles/shared/lib/map-pending-item";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";
import { MoneyText } from "@/shared/components/money-text";
import {
  StatusBadge,
  type StatusBadgeTone,
} from "@/shared/components/status-badge";
import { VehiclePhoto } from "@/shared/components/vehicle-photo";
import { resultKindLabel } from "@/shared/lib/glossary-labels";
import { cn } from "@/lib/utils";

export type VehicleStatusTone = StatusBadgeTone;

export interface IVehicleSummaryCardProps {
  href: string;
  plate: string;
  classLabel: string;
  title: string;
  modelLabel?: string;
  modelYear?: number;
  useLabel?: string;
  statusLabel?: string;
  statusTone?: VehicleStatusTone;
  monthExpense: number | null;
  monthResult?: number | null;
  resultKind?: string | null;
  /** When use is work, show Ganancia/Pérdida; personal only shows Gasto. */
  use?: string;
  currency?: string;
  currentOdometer?: number | null;
  nextPending?: IPendingItemApiItem | null;
  photoUrl?: string | null;
  /** Non-owner access badge (Administras / Colaboras / Solo consulta). */
  roleBadge?: string | null;
  className?: string;
}

/**
 * Vehicle card for list grids (VL-01).
 */
export function VehicleSummaryCard({
  href,
  plate,
  classLabel,
  title,
  modelLabel,
  modelYear,
  useLabel,
  statusLabel,
  statusTone = "success",
  monthExpense,
  monthResult,
  resultKind,
  use = "personal",
  currency = "COP",
  currentOdometer,
  nextPending,
  photoUrl,
  roleBadge,
  className,
}: IVehicleSummaryCardProps): JSX.Element {
  const showResult = use === "work" && resultKind === "profit";
  const resultTitle = resultKindLabel(resultKind, monthResult) || "Ganancia";
  const resultTone =
    monthResult == null
      ? "muted"
      : monthResult >= 0
        ? "success"
        : "destructive";
  const pendingChip = formatNextPendingChip(nextPending);
  const pendingTone: StatusBadgeTone =
    nextPending?.urgency === "overdue"
      ? "destructive"
      : nextPending?.urgency === "due_soon"
        ? "warning"
        : "success";

  return (
    <article
      className={cn(
        "group relative flex flex-col overflow-hidden rounded-2xl bg-surface-card shadow-sm ring-1 ring-border/60 transition-shadow hover:ring-primary/40 focus-within:ring-2 focus-within:ring-ring",
        className,
      )}
    >
      <Link
        href={href}
        className="absolute inset-0 z-0"
        aria-label={`Ver detalle de ${title}`}
      />
      <div className="pointer-events-none relative z-10 flex flex-1 flex-col">
        <div className="relative aspect-[16/10]">
          <VehiclePhoto
            className="h-full w-full"
            iconClassName="size-12"
            src={photoUrl}
            label={`Foto de ${title}`}
          />
          <div className="absolute top-3 left-3 flex flex-col gap-1">
            {useLabel ? (
              <span className="rounded-full bg-foreground/80 px-2.5 py-1 text-xs font-medium text-background">
                {useLabel}
              </span>
            ) : null}
            {roleBadge ? (
              <span className="rounded-full bg-primary/90 px-2.5 py-1 text-xs font-medium text-primary-foreground">
                {roleBadge}
              </span>
            ) : null}
          </div>
          <span className="absolute top-3 right-3 rounded-full bg-surface-card/95 px-2.5 py-1 text-xs font-semibold tracking-wide text-foreground ring-1 ring-border">
            {plate}
          </span>
        </div>

        <div className="flex flex-1 flex-col gap-3 p-4">
          <div>
            <p className="text-xs font-semibold tracking-wide text-muted-foreground uppercase">
              {classLabel}
              {modelYear ? ` · ${modelYear}` : ""}
            </p>
            <div className="mt-0.5 flex items-start justify-between gap-2">
              <div className="min-w-0">
                <h2 className="text-lg leading-7 font-semibold text-foreground group-hover:text-primary">
                  {title}
                </h2>
                {modelLabel ? (
                  <p className="mt-0.5 text-sm text-muted-foreground">
                    {modelLabel}
                  </p>
                ) : null}
              </div>
              {statusLabel ? (
                <StatusBadge
                  tone={statusTone}
                  className="shrink-0 rounded-lg px-3 py-2 text-sm font-medium"
                >
                  {statusLabel}
                </StatusBadge>
              ) : null}
            </div>
          </div>

          <div className={cn("grid gap-3", showResult ? "grid-cols-2" : "grid-cols-1")}>
            <div>
              <p className="text-xs text-muted-foreground">Gasto del mes</p>
              <MoneyText
                amount={monthExpense}
                currency={currency}
                className="text-base font-semibold"
              />
            </div>
            {showResult ? (
              <div>
                <p className="text-xs text-muted-foreground">
                  {resultTitle} del mes
                </p>
                <MoneyText
                  amount={monthResult}
                  currency={currency}
                  tone={resultTone}
                  className="text-base font-semibold"
                />
              </div>
            ) : null}
          </div>

          <div className="flex flex-wrap gap-x-4 gap-y-2 text-sm text-muted-foreground">
            {currentOdometer != null ? (
              <span className="inline-flex items-center gap-1.5">
                <Gauge className="size-3.5" aria-hidden />
                {new Intl.NumberFormat("es-CO").format(currentOdometer)} km
              </span>
            ) : null}
          </div>

          {pendingChip ? (
            <StatusBadge tone={pendingTone} className="w-fit">
              {pendingChip}
            </StatusBadge>
          ) : null}

          <div className="mt-auto border-t border-border pt-3">
            <span className="text-sm font-semibold text-primary">
              Ver detalle
            </span>
          </div>
        </div>
      </div>
    </article>
  );
}
