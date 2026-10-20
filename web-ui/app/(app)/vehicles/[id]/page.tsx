import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";

import { VehicleDetail } from "@/features/vehicles/vehicle-detail/vehicle-detail";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Detalle de vehículo",
  description:
    "Resumen del mes, eventos recientes y próximos vencimientos del vehículo.",
};

interface IVehicleDetailPageProps {
  params: Promise<{ id: string }>;
}

function VehicleDetailFallback(): JSX.Element {
  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <Skeleton className="h-5 w-48" />
      <Skeleton className="h-36 rounded-2xl" />
      <Skeleton className="h-12 w-full rounded-xl" />
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        {Array.from({ length: 4 }).map((_, index) => (
          <Skeleton key={index} className="h-28 rounded-2xl" />
        ))}
      </div>
    </div>
  );
}

/**
 * Vehicle detail route. Feature owns layout and data wiring.
 */
export default async function VehicleDetailPage({
  params,
}: IVehicleDetailPageProps): Promise<JSX.Element> {
  const { id } = await params;

  return (
    <Suspense fallback={<VehicleDetailFallback />}>
      <VehicleDetail vehicleId={id} />
    </Suspense>
  );
}
