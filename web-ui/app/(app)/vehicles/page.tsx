import type { Metadata } from "next";
import type { JSX } from "react";
import { Suspense } from "react";

import { VehicleList } from "@/features/vehicles/vehicle-list/vehicle-list";
import { Skeleton } from "@/shared/components/ui/skeleton";

export const instant = false;

export const metadata: Metadata = {
  title: "Vehículos",
  description:
    "Lista de tus vehículos en CarLedger: gastos, ingresos y vencimientos del mes.",
};

function VehiclesPageFallback(): JSX.Element {
  return (
    <div className="mx-auto w-full max-w-6xl space-y-6">
      <Skeleton className="h-16 w-full max-w-xl rounded-xl" />
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <Skeleton className="h-28 rounded-2xl" />
        <Skeleton className="h-28 rounded-2xl" />
        <Skeleton className="h-28 rounded-2xl" />
        <Skeleton className="h-28 rounded-2xl" />
      </div>
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <Skeleton className="h-80 rounded-2xl" />
        <Skeleton className="h-80 rounded-2xl" />
        <Skeleton className="h-80 rounded-2xl" />
      </div>
    </div>
  );
}

/**
 * Authenticated vehicles home. Sample data until GET /vehicles is available.
 */
export default function VehiclesPage(): JSX.Element {
  return (
    <Suspense fallback={<VehiclesPageFallback />}>
      <VehicleList />
    </Suspense>
  );
}
