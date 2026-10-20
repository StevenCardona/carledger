import type { JSX } from "react";
import { Car } from "lucide-react";

import { cn } from "@/lib/utils";

export interface IVehiclePhotoProps {
  className?: string;
  iconClassName?: string;
  /** Accessible label for the placeholder. */
  label?: string;
}

/**
 * Vehicle photo placeholder (no media pipeline in MVP).
 */
export function VehiclePhoto({
  className,
  iconClassName,
  label = "Foto del vehículo",
}: IVehiclePhotoProps): JSX.Element {
  return (
    <div
      role="img"
      aria-label={label}
      className={cn(
        "flex items-center justify-center bg-muted text-muted-foreground",
        className,
      )}
    >
      <Car className={cn("size-10 opacity-40", iconClassName)} aria-hidden />
    </div>
  );
}
