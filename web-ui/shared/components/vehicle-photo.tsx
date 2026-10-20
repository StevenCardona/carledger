import type { JSX } from "react";
import { Car } from "lucide-react";

import { cn } from "@/lib/utils";
import { assertSafeMediaUrl } from "@/shared/lib/assert-safe-media-url";

export interface IVehiclePhotoProps {
  className?: string;
  iconClassName?: string;
  /** Accessible label for the placeholder or image. */
  label?: string;
  /** Short-lived photo URL from the API; omit for placeholder. */
  src?: string | null;
}

/**
 * Vehicle photo: real image when `src` is set, otherwise muted car placeholder.
 */
export function VehiclePhoto({
  className,
  iconClassName,
  label = "Foto del vehículo",
  src,
}: IVehiclePhotoProps): JSX.Element {
  const safeSrc = assertSafeMediaUrl(src);

  if (safeSrc) {
    return (
      // eslint-disable-next-line @next/next/no-img-element -- signed blob URLs from object storage
      <img
        src={safeSrc}
        alt={label}
        className={cn("object-cover", className)}
      />
    );
  }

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
