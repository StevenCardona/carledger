import type { JSX } from "react";
import Link from "next/link";
import { Plus } from "lucide-react";

import { cn } from "@/lib/utils";

export interface IAddVehicleCardProps {
  href: string;
  label?: string;
  className?: string;
}

/**
 * Dashed CTA card to add a vehicle (grid companion or empty-state action).
 */
export function AddVehicleCard({
  href,
  label = "Agregar nuevo vehículo",
  className,
}: IAddVehicleCardProps): JSX.Element {
  return (
    <Link
      href={href}
      className={cn(
        "flex min-h-[280px] flex-col items-center justify-center gap-3 rounded-2xl border-2 border-dashed border-border bg-surface-card/50 p-6 text-center transition-colors hover:border-primary hover:bg-accent/40",
        className,
      )}
    >
      <span className="flex size-12 items-center justify-center rounded-full bg-accent text-primary">
        <Plus className="size-6" aria-hidden />
      </span>
      <span className="text-base font-semibold text-foreground">{label}</span>
    </Link>
  );
}
